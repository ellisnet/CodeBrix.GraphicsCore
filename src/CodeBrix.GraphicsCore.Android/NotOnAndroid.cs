using System;
using System.Runtime.CompilerServices;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// Puts an operation on the list of those that are not supported on Android. The operation's body is
/// <c>throw NotOnAndroid.Operation ()</c>. A test checks that every operation is either implemented or on this list.
/// </summary>
/// <param name="reason">Why it cannot be carried out with the public C# API of SkiaSharp or HarfBuzzSharp.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class NotOnAndroidAttribute(string reason) : Attribute
{
    /// <summary>Why the operation is not supported.</summary>
    public string Reason { get; } = reason;
}

/// <summary>The reasons that many operations share, and the exceptions.</summary>
internal static class NotOnAndroid
{
    /// <summary>CodeBrix.GraphicsCore has no code that calls the operation. A test fails when that changes.</summary>
    public const string NeverCalled = "CodeBrix.GraphicsCore never calls it.";

    /// <summary>The exception of an operation that is not supported at all.</summary>
    /// <param name="operation">Filled in by the compiler.</param>
    /// <returns>The exception to throw.</returns>
    public static PlatformNotSupportedException Operation([CallerMemberName] string operation = null) =>
        new PlatformNotSupportedException("CodeBrix.GraphicsCore: the operation " + operation + " is not supported on Android.");

    /// <summary>The exception of an operation that is supported, but not with these arguments.</summary>
    /// <param name="what">What is not supported, as the end of the sentence "is not supported on Android with ...".</param>
    /// <param name="operation">Filled in by the compiler.</param>
    /// <returns>The exception to throw.</returns>
    public static PlatformNotSupportedException With(string what, [CallerMemberName] string operation = null) =>
        new PlatformNotSupportedException("CodeBrix.GraphicsCore: the operation " + operation + " is not supported on Android with " + what + ".");
}
