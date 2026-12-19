using ModelContextProtocol.Protocol;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.IO;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Returns pictures from tools: a PNG image block the model can look at, and a text block with what it shows.
/// Images are scaled down to a longest side of <see cref="DefaultMaxSide"/> (at most <see cref="MaxSide"/>), since
/// every pixel costs the client context. With a save path (and Allow file access on) the PNG is written to disk too,
/// at full size.
/// </summary>
public static class McpImages
{
    public const int DefaultMaxSide = 768;
    public const int MinSide = 64;
    public const int MaxSide = 1536;

    /// <summary>
    /// A tool result with the image and, as JSON text, <paramref name="info"/> plus the image's size (and where it was
    /// saved). Takes ownership of nothing: the caller still disposes <paramref name="image"/>.
    /// </summary>
    public static CallToolResult Result(Image<Rgba32> image, object info, int? maxSide = null, string saveTo = null,
        string name = null)
    {
        // Kept at full size for compare_captures
        if (!string.IsNullOrWhiteSpace(name))
            McpCaptures.Store(name, image);

        var limit = Math.Clamp(maxSide ?? DefaultMaxSide, MinSide, MaxSide);

        string savedTo = null;

        if (!string.IsNullOrWhiteSpace(saveTo))
            savedTo = Save(image, saveTo);

        using var scaled = Fit(image, limit);
        using var stream = new MemoryStream();
        scaled.SaveAsPng(stream);

        return new CallToolResult
        {
            Content = new List<ContentBlock>
            {
                ImageContentBlock.FromBytes(stream.ToArray(), "image/png"),
                new TextContentBlock
                {
                    Text = ToJson(new
                    {
                        info,
                        width = scaled.Width,
                        height = scaled.Height,
                        sourceWidth = image.Width,
                        sourceHeight = image.Height,
                        savedTo,
                        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim()
                    })
                }
            }
        };
    }

    /// <summary>
    /// The same, from a viewport snapshot's pixels
    /// </summary>
    public static CallToolResult Result(SnapshotPixels pixels, object info, int? maxSide = null, string saveTo = null,
        string name = null)
    {
        if (pixels == null)
            throw Error("The image could not be read back from the GPU. Try again.");

        using var image = Image.LoadPixelData<Rgba32>(pixels.Rgba, pixels.Width, pixels.Height);
        return Result(image, info, maxSide, saveTo, name);
    }

    /// <summary>
    /// A copy scaled to fit <paramref name="limit"/> on its longest side (a plain copy when it already fits)
    /// </summary>
    public static Image<Rgba32> Fit(Image<Rgba32> image, int limit)
    {
        var longest = Math.Max(image.Width, image.Height);

        if (longest <= limit)
            return image.Clone();

        var scale = (double)limit / longest;
        var width = Math.Max(1, (int)Math.Round(image.Width * scale));
        var height = Math.Max(1, (int)Math.Round(image.Height * scale));

        return image.Clone(x => x.Resize(width, height));
    }

    private static string Save(Image<Rgba32> image, string path)
    {
        RequireFileAccessAllowed();

        if (!Path.IsPathFullyQualified(path))
            throw Error($"'{path}' is not a full path. Give an absolute path ending in .png.");

        if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            throw Error($"'{path}' doesn't end in .png.");

        try
        {
            var folder = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            image.SaveAsPng(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw Error($"Couldn't save the image to '{path}': {e.Message}");
        }

        return path;
    }
}
