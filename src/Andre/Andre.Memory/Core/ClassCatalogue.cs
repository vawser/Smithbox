using System.Globalization;

namespace Andre.Memory;

/// <summary>A class of the game that has a vtable.</summary>
/// <param name="Name">The class as the game names it</param>
/// <param name="Vtable">Its vtable, relative to the image base</param>
/// <param name="Size">The size the game allocates for it; 0 when no allocation was found</param>
/// <param name="Bases">Its bases and where each starts, nearest first</param>
public sealed record GameClass(string Name, uint Vtable, int Size, IReadOnlyList<(string Name, int Offset)> Bases);

/// <summary>The classes with a vtable in a game's executable, with or without a layout in this library, apart from the types compilers make out of templates and lambdas. Tells what an unknown object is.</summary>
public sealed class ClassCatalogue
{
    static readonly Dictionary<string, ClassCatalogue> loaded = [];

    readonly Dictionary<string, GameClass> byName = new(StringComparer.Ordinal);
    readonly Dictionary<uint, GameClass> byVtable = [];

    public IReadOnlyCollection<GameClass> Classes => byName.Values;

    ClassCatalogue(Stream stream)
    {
        using var reader = new StreamReader(stream);
        reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            var c = line.Split('\t');
            var entry = new GameClass(c[0], Hex(c[1]), (int)Hex(c[2]), [.. c[3].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(b => (b[..b.LastIndexOf('@')], (int)Hex(b[(b.LastIndexOf('@') + 1)..])))]);
            byName[entry.Name] = entry;
            if (entry.Vtable != 0) byVtable[entry.Vtable] = entry;
        }
    }

    static uint Hex(string text) => text.Length == 0 ? 0 : uint.Parse(text, NumberStyles.HexNumber);

    /// <summary>The catalogue of a game</summary>
    public static ClassCatalogue For(GameExecutable game)
    {
        lock (loaded)
        {
            if (loaded.TryGetValue(game.Name, out var known)) return known;
            var stream = typeof(ClassCatalogue).Assembly.GetManifestResourceStream($"{game.Name}.tsv") ?? throw new ArgumentException($"There is no class catalogue for {game.Name}");
            return loaded[game.Name] = new ClassCatalogue(stream);
        }
    }

    public GameClass? Find(string name) => byName.GetValueOrDefault(name);
    public GameClass? Find(uint vtable) => byVtable.GetValueOrDefault(vtable);

    /// <summary>What the object at an address is, going by its vtable; null when it isn't an object of a known class</summary>
    public unsafe GameClass? Identify(IMemory memory, nint address, int pointerSize = 8)
    {
        nint vtable;
        if (pointerSize == 8) { if (!memory.TryRead((nint*)address, out vtable)) return null; }
        else { if (!memory.TryRead((uint*)address, out var narrow)) return null; vtable = (nint)narrow; }
        long rva = vtable - memory.ImageBase;
        return rva is > 0 and <= uint.MaxValue ? Find((uint)rva) : null;
    }
}
