using SoulsFormats;

namespace Andre.Formats.GameRead;

/// <summary>
/// What was found in one file, or in one file inside it
/// </summary>
/// <param name="File">Name inside the saved file; empty for the saved file itself</param>
public sealed record GameReadResult(string File, GameReadReport Report);

/// <summary>
/// Checks the bytes of a file about to be written with every reader that knows its format, opening compression and
/// binders on the way. Elden Ring only so far. Thread-safe.
/// </summary>
public static class GameReadChecker
{
    // Binders nest (a chrbnd holds a tpf, an anibnd another anibnd), but never deeply
    private const int MaxDepth = 4;

    // FaceGen opens its archive with a loader of its own (140AEAF52), which is not traced. The model in the game's own file
    // breaks the rules of the normal model loader, so what is inside is not checked.
    private const string FaceGenBinder = ".fgbnd";

    // Creating a reader has no cost, and none of them keep state
    private static readonly IGameFileReader[] Readers =
        [.. typeof(IGameFileReader).Assembly.GetTypes()
            .Where(t => typeof(IGameFileReader).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false })
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .Select(t => (IGameFileReader)Activator.CreateInstance(t)!)];

    /// <summary>
    /// Files that broke a rule, with the most severe issue first in each.
    /// </summary>
    /// <param name="name">Name or path of the file, for the readers that go by extension</param>
    /// <param name="data">For a split binder, its header (.bhd)</param>
    /// <param name="splitData">For a split binder, its data (.bdt)</param>
    public static List<GameReadResult> Check(string name, ReadOnlyMemory<byte> data, ReadOnlyMemory<byte>? splitData = null)
    {
        var results = new List<GameReadResult>();
        CheckFile(FileName(name), "", data, splitData, 0, results);
        return results;
    }

    private static void CheckFile(string name, string inner, ReadOnlyMemory<byte> data, ReadOnlyMemory<byte>? splitData, int depth,
        List<GameReadResult> results)
    {
        // The readers see the compressed file too: its header has rules of its own
        var readable = RunReaders(name, inner, data, results);

        if (StartsWith(data, "DCX\0"u8))
        {
            if (!readable)
                return;

            data = DCX.Decompress(data.ToArray());

            if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
                name = name[..^4];

            readable = RunReaders(name, inner, data, results);
        }

        if (!readable || depth >= MaxDepth || name.EndsWith(FaceGenBinder, StringComparison.OrdinalIgnoreCase))
            return;

        IEnumerable<BinderFile> files;
        IDisposable? binder = null;

        if (StartsWith(data, "BND4"u8))
        {
            var bnd = BND4.Read(data.ToArray());
            files = bnd.Files;
        }
        else if (StartsWith(data, "BHF4"u8) && splitData is { } bdt)
        {
            var bxf = BXF4.Read(data.ToArray(), bdt.ToArray());
            files = bxf.Files;
            binder = bxf as IDisposable;
        }
        else
        {
            return;
        }

        using (binder)
        {
            foreach (var file in files)
            {
                var fileName = FileName(file.Name ?? $"ID {file.ID}");
                CheckFile(fileName, inner.Length > 0 ? $"{inner} > {fileName}" : fileName, file.Bytes, null, depth + 1, results);
            }
        }
    }

    /// <returns>False when a Fatal issue was found: what is inside can't be trusted to open</returns>
    private static bool RunReaders(string name, string inner, ReadOnlyMemory<byte> data, List<GameReadResult> results)
    {
        var file = new GameFile(data);
        var readable = true;

        foreach (var reader in Readers)
        {
            if (!reader.Handles(name, file))
                continue;

            var report = new GameReadReport(name);

            try
            {
                reader.Check(name, file, report);
            }
            catch (GameReadOutOfBoundsException e)
            {
                report.Fatal("OutOfBounds", e.Offset,
                    $"The file points to data outside itself: {e.Message}. The game doesn't check this, so it will likely crash.");
            }

            if (report.Issues.Count == 0)
                continue;

            report.Issues.Sort((a, b) => b.Severity.CompareTo(a.Severity));
            readable &= report.Issues[0].Severity != GameReadSeverity.Fatal;
            results.Add(new GameReadResult(inner, report));
        }

        return readable;
    }

    private static bool StartsWith(ReadOnlyMemory<byte> data, ReadOnlySpan<byte> magic) =>
        data.Length >= magic.Length && data.Span[..magic.Length].SequenceEqual(magic);

    private static string FileName(string path) => path[(path.LastIndexOfAny(['/', '\\']) + 1)..];
}
