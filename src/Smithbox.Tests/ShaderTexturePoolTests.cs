using StudioCore.Renderer;
using System.Text.RegularExpressions;

namespace SmithboxTests;

/// <summary>
/// The shaders clamp every index into the bindless texture pools. An index past a descriptor array is undefined, and on
/// AMD it loses the device (Claude/Documentation/AMD GPU Crash Plan.md §3.2).
/// </summary>
public class ShaderTexturePoolTests
{
    private static string ShaderFolder => Path.Combine(TestPaths.AssetsFolder, "Shaders");

    private static uint Define(string source, string name)
    {
        Match match = Regex.Match(source, $@"#define\s+{name}\s+(\d+)u");
        Assert.True(match.Success, $"TexturePools.glsl has no {name}");
        return uint.Parse(match.Groups[1].Value);
    }

    [Fact]
    public void PoolSizes_MatchTheRenderer()
    {
        var source = File.ReadAllText(Path.Combine(ShaderFolder, "TexturePools.glsl"));

        Assert.Equal(SceneRenderer.TexturePoolSize, Define(source, "TEXTURE_POOL_SIZE"));
        Assert.Equal(SceneRenderer.CubeTexturePoolSize, Define(source, "CUBE_TEXTURE_POOL_SIZE"));
        Assert.Equal(SceneRenderer.VolumeTexturePoolSize, Define(source, "VOLUME_TEXTURE_POOL_SIZE"));
    }

    [Fact]
    public void EveryPoolRead_GoesThroughAClamp()
    {
        // globalTextures[nonuniformEXT(x)], globalTexturesCube[...], globalTexturesVolume[...], where x isn't one of
        // the clamps
        var read = new Regex(@"globalTextures(Cube|Volume)?\[nonuniformEXT\((?!(Texture|CubeTexture|VolumeTexture)Index\()");

        var unclamped = Directory.EnumerateFiles(ShaderFolder, "*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".frag") || f.EndsWith(".vert") || f.EndsWith(".glsl") || f.EndsWith(".comp") ||
                        f.EndsWith(".geom"))
            .SelectMany(f => File.ReadAllLines(f).Select((line, i) => (File: f, Line: i + 1, Text: line)))
            .Where(l => read.IsMatch(l.Text))
            .Select(l => $"{Path.GetRelativePath(ShaderFolder, l.File)}:{l.Line}: {l.Text.Trim()}")
            .ToList();

        Assert.True(unclamped.Count == 0, "Unclamped pool reads:\n" + string.Join("\n", unclamped));
    }
}
