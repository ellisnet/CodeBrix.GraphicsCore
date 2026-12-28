using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Runs ONE test of this assembly again in a child process. <see cref="Run" /> restricts its Vulkan loader to chosen
/// drivers (VK_DRIVER_FILES / VK_ICD_FILENAMES), for the scenarios that need a machine with fewer adapters than this one.
/// The loader reads those variables when the process creates its Vulkan instance, and every other test of this process
/// shares the loader, so the restriction cannot be applied in-process. <see cref="RunUnrestricted" /> is for a scenario
/// that ends the process when it goes wrong: it works on every platform and reports how the child ended.
/// </summary>
/// <remarks>
/// The same test method plays both roles: launched normally it is the PARENT - it calls <see cref="Run" />, which
/// starts <c>dotnet exec</c> on this test assembly (xUnit's own command line, <c>-method</c>) filtered to that method, with <see cref="ScenarioVariable" /> set to
/// the method's name; in the child, <see cref="IsChild" /> is true, and the method does the work, records what
/// happened with <see cref="WriteOutcome" /> and returns. The parent then asserts on the recorded outcome.
/// </remarks>
internal static class ChildTestProcess
{
    /// <summary>The environment variable that names the scenario the child process runs.</summary>
    public const string ScenarioVariable = "CODEBRIX_GRAPHICSCORE_TEST_SCENARIO";

    /// <summary>The environment variable that names the file the child writes its outcome to.</summary>
    public const string OutputVariable = "CODEBRIX_GRAPHICSCORE_TEST_OUTPUT";

    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

    private static readonly string[] LavapipeManifests =
    {
        "/usr/share/vulkan/icd.d/lvp_icd.json",
        "/usr/share/vulkan/icd.d/lvp_icd.x86_64.json",
        "/usr/local/share/vulkan/icd.d/lvp_icd.json",
        "/etc/vulkan/icd.d/lvp_icd.json",
    };

    /// <summary>True inside the child process launched for <paramref name="scenario" />.</summary>
    /// <param name="scenario">The scenario (the test method's name).</param>
    /// <returns>True in the child.</returns>
    public static bool IsChild(string scenario) => Environment.GetEnvironmentVariable(ScenarioVariable) == scenario;

    /// <summary>Mesa's lavapipe ICD manifest on this machine, or null.</summary>
    public static string LavapipeManifest
    {
        get
        {
            foreach (string path in LavapipeManifests)
            {
                if (File.Exists(path)) return path;
            }

            return null;
        }
    }

    /// <summary>Skips the calling test unless it can restrict the Vulkan loader (Linux, natives present).</summary>
    public static void RequireRestrictableVulkan()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Restricting the adapters through the Vulkan loader's driver list is exercised on Linux, where Vulkan is the only backend.");
        NativeLibraryPresence.RequireNative();
    }

    /// <summary>Skips the calling test unless Mesa's lavapipe is installed.</summary>
    /// <returns>Its ICD manifest.</returns>
    public static string RequireLavapipe()
    {
        RequireRestrictableVulkan();
        string manifest = LavapipeManifest;
        Assert.SkipWhen(manifest == null, "Mesa's lavapipe (the Vulkan software adapter; Debian package mesa-vulkan-drivers) is not installed.");
        return manifest;
    }

    /// <summary>Writes the child's outcome for the parent (call it only in the child).</summary>
    /// <param name="outcome">What happened, as name / value pairs.</param>
    public static void WriteOutcome(IDictionary<string, string> outcome)
    {
        string path = Environment.GetEnvironmentVariable(OutputVariable);
        File.WriteAllText(path, JsonSerializer.Serialize(outcome), Encoding.UTF8);
    }

    /// <summary>
    /// Runs one test method of this assembly in a child process whose Vulkan loader sees only
    /// <paramref name="driverManifest" />, and returns the outcome the child wrote.
    /// </summary>
    /// <param name="testClass">The test class.</param>
    /// <param name="method">The test method's name (also the scenario name).</param>
    /// <param name="driverManifest">The only Vulkan ICD manifest the child may load (a missing file: no driver at all).</param>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns>The outcome.</returns>
    public static Dictionary<string, string> Run(Type testClass, string method, string driverManifest, CancellationToken cancellationToken)
    {
        (int exitCode, Dictionary<string, string> outcome, string log) = Start(testClass, method, driverManifest, cancellationToken);
        Assert.True(outcome != null, "The child process wrote no outcome (exit code " + exitCode + "):\n" + log);
        return outcome;
    }

    /// <summary>
    /// Runs one test method of this assembly in a child process with the same adapters as this one, and returns how it
    /// ended. A child that ends early leaves the outcome it wrote last.
    /// </summary>
    /// <param name="testClass">The test class.</param>
    /// <param name="method">The test method's name (also the scenario name).</param>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns>The exit code, the outcome (null when the child wrote none) and what the child printed.</returns>
    public static (int ExitCode, Dictionary<string, string> Outcome, string Log) RunUnrestricted(Type testClass, string method, CancellationToken cancellationToken)
        => Start(testClass, method, null, cancellationToken);

    private static (int ExitCode, Dictionary<string, string> Outcome, string Log) Start(Type testClass, string method, string driverManifest, CancellationToken cancellationToken)
    {
        string folder = Path.Combine(Path.GetTempPath(), "codebrix-graphicscore-child-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string output = Path.Combine(folder, "outcome.json");
            ProcessStartInfo start = new ProcessStartInfo(DotnetHost())
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            start.ArgumentList.Add("exec");
            start.ArgumentList.Add(testClass.Assembly.Location);
            start.ArgumentList.Add("-method");
            start.ArgumentList.Add(testClass.FullName + "." + method);
            start.ArgumentList.Add("-noLogo");
            start.ArgumentList.Add("-noColor");
            if (driverManifest != null)
            {
                foreach (string variable in new[] { "VK_ADD_DRIVER_FILES", "VK_LOADER_DRIVERS_SELECT", "VK_LOADER_DRIVERS_DISABLE", "VK_INSTANCE_LAYERS", "VK_LOADER_LAYERS_ENABLE" })
                {
                    start.Environment.Remove(variable);
                }

                start.Environment["VK_DRIVER_FILES"] = driverManifest;
                start.Environment["VK_ICD_FILENAMES"] = driverManifest;
            }

            start.Environment[ScenarioVariable] = method;
            start.Environment[OutputVariable] = output;

            using Process process = Process.Start(start);
            Task<string> standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
            Task<string> standardError = process.StandardError.ReadToEndAsync(cancellationToken);
            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(Timeout);
            try
            {
                process.WaitForExitAsync(timeout.Token).GetAwaiter().GetResult();
            }
            catch (OperationCanceledException)
            {
                process.Kill(true);
                throw;
            }

            string log = standardOutput.GetAwaiter().GetResult() + standardError.GetAwaiter().GetResult();
            Dictionary<string, string> outcome = File.Exists(output) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(output)) : null;
            return (process.ExitCode, outcome, log);
        }
        finally
        {
            try
            {
                Directory.Delete(folder, true);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                // A leftover temporary folder is harmless.
            }
        }
    }

    /// <summary>A path to a driver manifest that does not exist: the child's Vulkan loader then finds no driver at all.</summary>
    /// <returns>The path.</returns>
    public static string MissingManifest() => Path.Combine(Path.GetTempPath(), "codebrix-graphicscore-no-such-driver-" + Guid.NewGuid().ToString("N") + ".json");

    private static string DotnetHost()
    {
        string host = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
        if (!string.IsNullOrEmpty(host) && File.Exists(host)) return host;
        string current = Environment.ProcessPath;
        if (current != null && Path.GetFileNameWithoutExtension(current) == "dotnet") return current;
        return "dotnet";
    }
}
