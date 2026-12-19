using ModelContextProtocol.Protocol;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Named captures (MCP Analysis.md §11.4, V7): any image tool given a 'name' keeps its full-size image here, so two
/// can be compared (before and after an edit). Kept in memory only, the most recent <see cref="Capacity"/>.
/// </summary>
public static class McpCaptures
{
    public const int Capacity = 16;

    private static readonly object Lock = new();
    private static readonly List<(string Name, Image<Rgba32> Image, DateTime Time)> Entries = new();

    public static void Store(string name, Image<Rgba32> image)
    {
        name = name.Trim();
        var copy = image.Clone();

        lock (Lock)
        {
            var existing = Entries.FindIndex(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase));

            if (existing >= 0)
            {
                Entries[existing].Image.Dispose();
                Entries.RemoveAt(existing);
            }

            Entries.Add((name, copy, DateTime.Now));

            while (Entries.Count > Capacity)
            {
                Entries[0].Image.Dispose();
                Entries.RemoveAt(0);
            }
        }
    }

    public static List<object> List()
    {
        lock (Lock)
        {
            return Entries.Select(e => (object)new
            {
                name = e.Name,
                width = e.Image.Width,
                height = e.Image.Height,
                time = e.Time.ToString("HH:mm:ss")
            }).ToList();
        }
    }

    private static Image<Rgba32> Get(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error("A capture name is required.");

        lock (Lock)
        {
            var entry = Entries.FirstOrDefault(e => string.Equals(e.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

            return entry.Image?.Clone()
                   ?? throw Error($"No capture named '{name}'. Captures kept: " +
                                  (Entries.Count == 0 ? "none" : string.Join(", ", Entries.Select(e => e.Name))) +
                                  ". Give 'name' to an image tool to keep one.");
        }
    }

    /// <summary>
    /// Compares two captures: the share of pixels whose largest channel difference is over the threshold, the
    /// bounds of the change, and an image of A and B side by side over a difference image (changed pixels red over
    /// A darkened).
    /// </summary>
    public static CallToolResult Compare(string a, string b, int threshold, int? maxSide)
    {
        using var imageA = Get(a);
        using var imageB = Get(b);

        if (imageA.Width != imageB.Width || imageA.Height != imageB.Height)
            throw Error($"The captures differ in size ({imageA.Width}x{imageA.Height} and {imageB.Width}x{imageB.Height}); " +
                        "capture both at the same width and height.");

        var width = imageA.Width;
        var height = imageA.Height;
        threshold = Math.Clamp(threshold, 0, 255);

        using var diff = new Image<Rgba32>(width, height);
        long changed = 0;
        var maxDelta = 0;
        int minX = width, minY = height, maxX = -1, maxY = -1;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var pa = imageA[x, y];
                var pb = imageB[x, y];
                var delta = Math.Max(Math.Abs(pa.R - pb.R), Math.Max(Math.Abs(pa.G - pb.G), Math.Abs(pa.B - pb.B)));
                maxDelta = Math.Max(maxDelta, delta);

                if (delta > threshold)
                {
                    changed++;
                    minX = Math.Min(minX, x);
                    minY = Math.Min(minY, y);
                    maxX = Math.Max(maxX, x);
                    maxY = Math.Max(maxY, y);

                    // Brighter for a bigger change, so faint changes still show
                    var level = (byte)Math.Clamp(128 + delta / 2, 0, 255);
                    diff[x, y] = new Rgba32(level, 0, 0, 255);
                }
                else
                {
                    diff[x, y] = new Rgba32((byte)(pa.R / 4), (byte)(pa.G / 4), (byte)(pa.B / 4), 255);
                }
            }
        }

        // A | B on top, the difference below
        using var sheet = new Image<Rgba32>(width * 2, height * 2, new Rgba32(32, 32, 32, 255));
        sheet.Mutate(c => c
            .DrawImage(imageA, new Point(0, 0), 1f)
            .DrawImage(imageB, new Point(width, 0), 1f)
            .DrawImage(diff, new Point(width / 2, height), 1f));

        var total = (long)width * height;
        var limit = Math.Clamp(maxSide ?? McpImages.DefaultMaxSide, McpImages.MinSide, McpImages.MaxSide);
        using var scaled = McpImages.Fit(sheet, limit);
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
                        a = a.Trim(),
                        b = b.Trim(),
                        layout = "top left: a; top right: b; bottom: changed pixels in red over a, darkened",
                        threshold,
                        changedPixels = changed,
                        changedPercent = Math.Round(100.0 * changed / total, 3),
                        maxChannelDelta = maxDelta,
                        changedBounds = changed == 0 ? null : new { x = minX, y = minY, width = maxX - minX + 1, height = maxY - minY + 1 },
                        identical = maxDelta == 0
                    })
                }
            }
        };
    }
}
