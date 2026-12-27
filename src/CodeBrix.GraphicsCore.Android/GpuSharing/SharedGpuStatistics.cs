namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>Counters of a <see cref="SharedGpuDevice" />.</summary>
/// <param name="CreatedTextures">Textures created that Skia can draw into.</param>
/// <param name="LiveTextures">Those of them the application still has a handle of, and every texture Skia uses.</param>
/// <param name="SkiaSessions">Textures Skia holds at least one wrapper of.</param>
/// <param name="Waiting">What Skia has finished with and the next collection lets go of.</param>
/// <param name="Submits">Submits of both sides.</param>
/// <param name="HandOvers">Layout moves made for Skia.</param>
/// <param name="Settles">Textures put back into the agreed layout by an extra Skia pass.</param>
internal readonly record struct SharedGpuStatistics(long CreatedTextures, int LiveTextures, int SkiaSessions, int Waiting, long Submits, long HandOvers, long Settles);
