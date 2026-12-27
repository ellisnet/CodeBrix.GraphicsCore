using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests.WebGpuBindings;

/// <summary>
/// The WebGPU operations are passed on to CodeBrix.WebGpu.Native with casts only, so the two bindings have to agree. These
/// tests fail when a new version of either one changes a signature, a layout, a value, or what a function does.
/// </summary>
public class WebGpuBindingTests
{
    private const string AcceptedName = "accepted-binding-differences.txt";

    // To accept a change: read what is new, decide whether AndroidWebGpu has to treat it by hand, and copy the file this
    // test writes over the one in the source folder.
    [Fact]
    public void the_bindings_differ_only_where_the_reviewed_list_says_so()
    {
        //Arrange
        string[] accepted = File.ReadAllLines(Path.Combine(RepositoryFiles.Root, "tests", "CodeBrix.GraphicsCore.Android.Tests", "WebGpu", AcceptedName)).Where(line => line.Length > 0 && line[0] != '#').ToArray();

        //Act
        string[] found = BindingComparer.Compare();
        string written = Path.Combine(AppContext.BaseDirectory, AcceptedName);
        File.WriteAllLines(written, found);

        //Assert
        found.Except(accepted).Should().BeEmpty("nothing else may differ; the complete new list is {0}", written);
        accepted.Except(found).Should().BeEmpty("the list has nothing that is no longer so; the complete new list is {0}", written);
    }

    [Fact]
    public void no_operation_ends_the_process_because_the_engine_lacks_it()
    {
        //Act
        string[] ending = BindingComparer.Operations.Select(operation => operation.Name).Where(name => BindingComparer.StatusOf(name) == "AbortsUnimplemented").ToArray();

        //Assert
        ending.Should().BeEmpty();
    }

    [Theory]
    [InlineData("android-arm64", 183)]
    [InlineData("android-x64", 62)]
    public void the_android_native_exports_every_function(string runtimeIdentifier, int machine)
    {
        //Arrange
        string package = typeof(WebGpuBindingTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(data => data.Key == "WebGpuPackage").Value;

        //Act
        (int Machine, System.Collections.Generic.HashSet<string> Names) native = ElfExports.Read(Path.Combine(package, "runtimes", runtimeIdentifier, "native", "libcodebrix_wgpu.so"));

        //Assert
        native.Machine.Should().Be(machine);
        BindingComparer.Operations.Select(operation => "wgpu" + operation.Name).Except(native.Names).Should().BeEmpty();
    }
}
