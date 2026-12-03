using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using System.Numerics;

namespace StudioCore.Renderer;

/// <summary>
///     The colour (and opacity) a map collision part is drawn in for its hit filter (MSB HitFilterID), as set in the
///     Viewport preferences (<see cref="ViewportSettings.Viewport_Collision_Hit_Filter_Colors" />). The colour reaches
///     the collision shader as the instance's tint (<see cref="MeshRenderableProxy.HitFilter" />), so parts sharing a
///     collision model can still differ. The values are kept per game, as the same value means different things in
///     each.
/// </summary>
public static class CollisionHitFilterColors
{
    /// <summary>The game the colours are looked up for: the selected project's.</summary>
    public static string CurrentGame => Smithbox.Orchestrator?.SelectedProject?.Descriptor.ProjectType.ToString() ?? "";

    public static string Key(string game, int hitFilter) => $"{game}_{hitFilter}";

    /// <summary>
    ///     The colour of a hit filter, RGBA 0-1: the one set in the preferences, or else the default. Null when parts
    ///     aren't coloured by hit filter, so they keep the colour of their collision type.
    /// </summary>
    public static Vector4? GetTint(int hitFilter)
    {
        if (!RenderSettings.Viewport.Viewport_Collision_Color_By_Hit_Filter)
            return null;

        return Get(CurrentGame, hitFilter);
    }

    public static Vector4 Get(string game, int hitFilter)
    {
        return RenderSettings.Viewport.Viewport_Collision_Hit_Filter_Colors.TryGetValue(Key(game, hitFilter), out var color)
            ? color
            : GetDefault(game, hitFilter);
    }

    public static void Set(string game, int hitFilter, Vector4 color)
    {
        RenderSettings.Viewport.Viewport_Collision_Hit_Filter_Colors[Key(game, hitFilter)] = color;
        Changed();
    }

    public static void Reset(string game, int hitFilter)
    {
        if (RenderSettings.Viewport.Viewport_Collision_Hit_Filter_Colors.Remove(Key(game, hitFilter)))
            Changed();
    }

    /// <summary>
    ///     The player's own collision (8, or Map (100) in DS2) keeps the usual collision colour; the other values are
    ///     spread round the colour wheel by the golden angle, so neighbouring values stand apart.
    /// </summary>
    public static Vector4 GetDefault(string game, int hitFilter)
    {
        if (FirstPersonCollisionReader.IsPlayerHitFilter(game, hitFilter))
        {
            var c = RenderSettings.Viewport.Viewport_Collision_Color / 255f;
            return new Vector4(c, 1f);
        }

        var hue = (hitFilter * 137.508f) % 360f / 360f;
        return new Vector4(HsvToRgb(hue, 0.65f, 1f), 1f);
    }

    /// <summary>Whether a hit filter of the current game is drawn see-through, so collision has to be blended.</summary>
    public static bool AnyTranslucent()
    {
        if (!RenderSettings.Viewport.Viewport_Collision_Color_By_Hit_Filter)
            return false;

        var prefix = CurrentGame + "_";

        foreach (var (key, color) in RenderSettings.Viewport.Viewport_Collision_Hit_Filter_Colors)
        {
            if (color.W < 1f && key.StartsWith(prefix, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    /// <summary>Makes the drawn collision take up changed colours. Cheap: only the instances are rewritten.</summary>
    public static void Changed()
    {
        MeshProviderCache.UpdateCollisionRenderables();
    }

    private static Vector3 HsvToRgb(float h, float s, float v)
    {
        var i = (int)(h * 6f) % 6;
        var f = h * 6f - MathF.Floor(h * 6f);
        var p = v * (1f - s);
        var q = v * (1f - f * s);
        var t = v * (1f - (1f - f) * s);

        return i switch
        {
            0 => new Vector3(v, t, p),
            1 => new Vector3(q, v, p),
            2 => new Vector3(p, v, t),
            3 => new Vector3(p, q, v),
            4 => new Vector3(t, p, v),
            _ => new Vector3(v, p, q)
        };
    }
}
