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
}
