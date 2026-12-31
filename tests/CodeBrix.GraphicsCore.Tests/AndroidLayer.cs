using System;
using System.Diagnostics;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>The Android library, on which these tests run as well (MAINTAINER-README.txt, THE ANDROID LIBRARY).</summary>
internal static class AndroidLayer
{
    /// <summary>
    /// Skips the rest of a test on the Android library, because it is about something only the desktop library has. In the
    /// other test projects the call is not compiled.
    /// </summary>
    /// <param name="reason">What is different on Android.</param>
    [Conditional("ANDROID_LAYER")]
    public static void Skip(string reason) => Assert.Skip("On the Android library: " + reason);

    /// <summary>
    /// Skips the rest of a test on the Android library when it runs on Windows. The library only ever runs on Android, and
    /// the engines it calls do something on Windows that they do not do there. In the other test projects the call is not
    /// compiled.
    /// </summary>
    /// <param name="reason">What the engines do on Windows.</param>
    [Conditional("ANDROID_LAYER")]
    public static void SkipOnWindows(string reason) => Assert.SkipWhen(OperatingSystem.IsWindows(), "On the Android library, on Windows: " + reason);

    /// <summary>
    /// Skips the rest of a test on the Android library when it runs on macOS, where the engines it calls do something that
    /// they do not do on Android. In the other test projects the call is not compiled.
    /// </summary>
    /// <param name="reason">What is different on macOS.</param>
    [Conditional("ANDROID_LAYER")]
    public static void SkipOnMacOS(string reason) => Assert.SkipWhen(OperatingSystem.IsMacOS(), "On the Android library, on macOS: " + reason);
}
