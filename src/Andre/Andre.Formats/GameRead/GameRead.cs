using System.Buffers.Binary;
using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// What the game does with a file that breaks a rule
/// </summary>
public enum GameReadSeverity
{
    /// <summary>Loads, but not as written: a value is ignored, or replaced</summary>
    Notice,

    /// <summary>Loads, but the game reads wrong or unrelated data</summary>
    Wrong,

    /// <summary>The game refuses the file, or reads outside it (usually a crash)</summary>
    Fatal,
}

/// <summary>
/// One place where the game would read a file differently from what was meant
/// </summary>
/// <param name="Rule">Rule ID, as listed in Claude/Documentation/File Read Rules (ER) and those of the other games</param>
/// <param name="Offset">Position in the decompressed file, or -1</param>
public sealed record GameReadIssue(string Rule, GameReadSeverity Severity, long Offset, string Message);

/// <param name="savedAs">Name of the file being saved, when this one is inside it</param>
public sealed class GameReadReport(string file, GameReadProfile game, string savedAs = "")
{
    /// <summary>One broken rule can hit every vertex or key, so only this many are kept for each</summary>
    public const int MaxPerRule = 20;

    private readonly Dictionary<string, int> counts = [];

    public string File { get; } = file;

    /// <summary>The game the file is for</summary>
    public GameReadProfile Game { get; } = game;
    public List<GameReadIssue> Issues { get; } = [];
    public IReadOnlyDictionary<string, int> Counts => counts;

    /// <summary>A Fatal problem was found, even if it is only a notice in this file</summary>
    public bool Broken { get; private set; }

    public void Add(string rule, GameReadSeverity severity, long offset, string message)
    {
        Broken |= severity == GameReadSeverity.Fatal;
        if (severity > GameReadSeverity.Notice && Game.IsOwnMistake(rule, savedAs.Length > 0 ? savedAs : File, File)) severity = GameReadSeverity.Notice;

        var n = counts[rule] = counts.GetValueOrDefault(rule) + 1;
        if (n <= MaxPerRule)
            Issues.Add(new GameReadIssue(rule, severity, offset, message));
    }

    public void Fatal(string rule, long offset, string message) => Add(rule, GameReadSeverity.Fatal, offset, message);
    public void Wrong(string rule, long offset, string message) => Add(rule, GameReadSeverity.Wrong, offset, message);
    public void Notice(string rule, long offset, string message) => Add(rule, GameReadSeverity.Notice, offset, message);
}

/// <summary>
/// A read past the end of the file. The game has no bounds checks, so it would read whatever follows in memory.
/// </summary>
public sealed class GameReadOutOfBoundsException(long offset, long size, long length)
    : Exception($"0x{size:X} bytes at 0x{offset:X} are outside the file (0x{length:X} bytes)")
{
    public long Offset { get; } = offset;
}

/// <summary>
/// The bytes of a decompressed file, read the way the game does: by absolute offset, little endian
/// </summary>
public sealed class GameFile(ReadOnlyMemory<byte> data)
{
    public ReadOnlyMemory<byte> Data { get; } = data;
    public long Length => Data.Length;

    public bool Has(long offset, long size) => offset >= 0 && size >= 0 && offset <= Length && size <= Length - offset;

    public ReadOnlySpan<byte> Span(long offset, long size)
    {
        if (!Has(offset, size))
            throw new GameReadOutOfBoundsException(offset, size, Length);
        return Data.Span.Slice((int)offset, (int)size);
    }

    public byte U8(long o) => Span(o, 1)[0];
    public ushort U16(long o) => BinaryPrimitives.ReadUInt16LittleEndian(Span(o, 2));
    public short I16(long o) => BinaryPrimitives.ReadInt16LittleEndian(Span(o, 2));
    public uint U32(long o) => BinaryPrimitives.ReadUInt32LittleEndian(Span(o, 4));
    public int I32(long o) => BinaryPrimitives.ReadInt32LittleEndian(Span(o, 4));
    public long I64(long o) => BinaryPrimitives.ReadInt64LittleEndian(Span(o, 8));
    public float F32(long o) => BinaryPrimitives.ReadSingleLittleEndian(Span(o, 4));

    /// <summary>A zero-terminated UTF-16 string. The game reads until the terminator, so one must be in the file.</summary>
    public string Utf16(long o)
    {
        var end = o;
        while (U16(end) != 0) end += 2;
        return Encoding.Unicode.GetString(Span(o, end - o));
    }

    public string Ascii(long o)
    {
        var end = o;
        while (U8(end) != 0) end++;
        return Encoding.ASCII.GetString(Span(o, end - o));
    }
}

/// <summary>
/// Reads one format the way the game's executable does. Deliberately doesn't use SoulsFormats: a mistake shared by
/// Smithbox's reader and writer would pass a round trip.
/// </summary>
public interface IGameFileReader
{
    /// <summary>Whether this reader is for the file (by its content first, then its name)</summary>
    bool Handles(string name, GameFile file);

    /// <summary>Reads the whole file, adding an issue for each rule it breaks. May throw GameReadOutOfBoundsException.</summary>
    void Check(string name, GameFile file, GameReadReport report);
}
