namespace CodeBrix.GraphicsCore.Skia;

/// <summary>
/// The version of the native Skia C API this library is built against: Skia milestone 159, increment 0. The native
/// library reports its own values through <c>sk_version_get_milestone</c> and <c>sk_version_get_increment</c>, and
/// <see cref="SkiaSharpVersion" /> compares the two.
/// </summary>
internal static class VersionConstants
{
    /// <summary>The Skia milestone of the native library.</summary>
    public const int Milestone = 159;

    /// <summary>The C API increment within the milestone.</summary>
    public const int Increment = 0;
}
