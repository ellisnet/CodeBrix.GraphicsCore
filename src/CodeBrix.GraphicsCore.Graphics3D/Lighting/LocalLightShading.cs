using System;
using System.Collections.Generic;
using System.Numerics;

namespace CodeBrix.GraphicsCore.Graphics3D.Lighting;

/// <summary>
/// The shader's local-light curves on the CPU and the choice of the lights a view shades (the WebPlatform graphics
/// crate's local_lights.rs). Host-tested; allocation-free.
/// </summary>
internal static class LocalLightShading
{
    /// <summary>The distance below which a local light no longer brightens (the inverse square would grow without bound at the light itself): 1 cm.</summary>
    private const float MinDistance = 0.01f;

    /// <summary>What a light's reach is made longer by when instances are compared with it, as a part of the distances in it.</summary>
    private const float ReachMargin = 1e-4f;

    /// <summary>
    /// What a box is made larger by on every side, as a part of its half diagonal: with four samples a pixel on a
    /// triangle's edge is shaded at a position a little outside the triangle.
    /// </summary>
    private const float OutlineMargin = 0.5f;

    /// <summary>The shader's distance curve, with the range given as its inverse (0 = infinite).</summary>
    /// <param name="distance">The distance.</param>
    /// <param name="inverseRange">1 / range, 0 for an infinite range.</param>
    /// <returns>The factor.</returns>
    public static float FalloffFactor(float distance, float inverseRange)
    {
        float x = distance * inverseRange;
        float x2 = x * x;
        float window = Math.Clamp(1f - (x2 * x2), 0f, 1f);
        float d = MathF.Max(distance, MinDistance);
        return window * window / (d * d);
    }

    /// <summary>The shader's cone curve on cosines: 1 at or inside the inner cone, 0 at or outside the outer one, a smooth step between (a hard step where the two are equal).</summary>
    /// <param name="cosine">The cosine of the angle from the axis.</param>
    /// <param name="cosInner">The cosine of the inner angle.</param>
    /// <param name="cosOuter">The cosine of the outer angle.</param>
    /// <returns>The factor.</returns>
    public static float ConeFactor(float cosine, float cosInner, float cosOuter)
    {
        float t = Math.Clamp((cosine - cosOuter) / MathF.Max(cosInner - cosOuter, 1e-4f), 0f, 1f);
        return t * t * (3f - (2f * t));
    }

    /// <summary>The spheres the chosen lights reach, for <see cref="Reaching" />: where each is (xyz) and its range with a small margin for the shader's rounding (w).</summary>
    /// <param name="lights">The lights.</param>
    /// <param name="chosen">The chosen lights.</param>
    /// <param name="spheres">Receives a sphere for each chosen light.</param>
    public static void Reaches(IReadOnlyList<LocalLight> lights, ReadOnlySpan<int> chosen, Span<Vector4> spheres)
    {
        for (int index = 0; index < chosen.Length; index++)
        {
            LocalLight light = lights[chosen[index]];
            spheres[index] = new Vector4(light.Position, light.Range + (ReachMargin * (light.Range + light.Position.Length())));
        }
    }

    /// <summary>
    /// Which lights can light anything inside a box: bit i is set when the sphere light i reaches touches the world-space
    /// box around the transformed box. Never leaves out a light that reaches a point of the box (a light gives nothing
    /// at or beyond its range), so with one sample the picture is the same as with every light. With four samples a
    /// pixel on an outline can lie further outside the model than the margin: there it gets less light than with every
    /// light. No allocation.
    /// </summary>
    /// <param name="spheres">The lights' spheres (<see cref="Reaches" />), at most 31.</param>
    /// <param name="boundsMin">The box's minimum, in model space.</param>
    /// <param name="boundsMax">The box's maximum.</param>
    /// <param name="world">The box's world matrix.</param>
    /// <returns>The bits.</returns>
    public static uint Reaching(ReadOnlySpan<Vector4> spheres, Vector3 boundsMin, Vector3 boundsMax, in Matrix4x4 world)
    {
        Vector3 center = Vector3.Transform((boundsMin + boundsMax) * 0.5f, world);
        Vector3 half = (boundsMax - boundsMin) * 0.5f;
        Vector3 extent = (Vector3.Abs(new Vector3(world.M11, world.M12, world.M13)) * half.X)
            + (Vector3.Abs(new Vector3(world.M21, world.M22, world.M23)) * half.Y)
            + (Vector3.Abs(new Vector3(world.M31, world.M32, world.M33)) * half.Z);
        float margin = (ReachMargin * center.Length()) + (OutlineMargin * extent.Length());
        uint reaching = 0;
        for (int index = 0; index < spheres.Length; index++)
        {
            Vector4 sphere = spheres[index];
            Vector3 outside = Vector3.Max(Vector3.Abs(new Vector3(sphere.X, sphere.Y, sphere.Z) - center) - extent, Vector3.Zero);
            float reach = sphere.W + margin;

            // Written so that an infinite range and a box that is not a number keep the light.
            if (!(outside.LengthSquared() > reach * reach)) reaching |= 1u << index;
        }

        return reaching;
    }

    /// <summary>
    /// The local lights the renderer shades for a view, at most <paramref name="chosen" />'s length, as indices into
    /// <paramref name="lights" />, most important first: every light that is lit (<see cref="LocalLight.IsLit" />) and
    /// whose reach (the sphere of its range) is not entirely outside <paramref name="view" />, ordered by
    /// <see cref="LocalLight.Importance" /> (equal importance keeps the list order). No allocation.
    /// </summary>
    /// <param name="lights">The lights (null entries are skipped).</param>
    /// <param name="cameraPosition">The camera position.</param>
    /// <param name="view">The view volume.</param>
    /// <param name="chosen">Receives the chosen indices; its length is the limit.</param>
    /// <param name="importance">Scratch space at least as long as <paramref name="chosen" />.</param>
    /// <returns>How many were chosen.</returns>
    public static int Select(IReadOnlyList<LocalLight> lights, Vector3 cameraPosition, CullVolume view, Span<int> chosen, Span<float> importance)
    {
        int limit = chosen.Length;
        int count = 0;
        if (lights == null || limit == 0) return 0;
        for (int index = 0; index < lights.Count; index++)
        {
            LocalLight light = lights[index];
            if (light == null || !light.IsLit || !view.IntersectsSphere(light.Position, light.Range)) continue;
            float value = light.Importance(cameraPosition);

            // A stable descending insertion: after every light of equal or higher importance already kept.
            int at = count;
            while (at > 0 && importance[at - 1] < value) at--;
            if (at >= limit) continue;
            int last = Math.Min(count, limit - 1);
            for (int move = last; move > at; move--)
            {
                chosen[move] = chosen[move - 1];
                importance[move] = importance[move - 1];
            }

            chosen[at] = index;
            importance[at] = value;
            if (count < limit) count++;
        }

        return count;
    }
}
