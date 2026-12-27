using StudioCore.Application;
using StudioCore.Memory;
using System.Globalization;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// The FMG Reloader in DS2 (32-bit) and DS2S, which have no binders: the text manager loads loose FMGs by name from
/// menu/text/{language}. A fixed list stays loaded (item names, menus; three of them only for the title screen), and up to four maps
/// each have a talk and a bloodmes FMG while they are loaded. Traced with Claude/Tools/X86Exe and BhvExeSurvey.
///
/// Each file's resource owns its buffer and frees it itself; the manager only keeps a pointer into it, set when the load
/// finishes. So a reload writes the FMG to memory of our own and points the manager at it: no game code runs, and
/// unloading the map just drops our pointer.
///
/// Version 1 FMGs. DS2 turns the string offset table offset at +14 into a pointer; DS2S leaves it relative. Both undo what
/// they did to the buffer before letting go of the resource, which can be used again without reading the file. That undo
/// goes to our block after a reload, so the reloader does it to the game's buffer (<see cref="RestoreGameTexts"/>).
/// </summary>
public partial class FmgReloader
{
    /// <summary>Where one of the two exes keeps its text. The At values are positions in the matched bytes.</summary>
    private record TextManagerLayout(
        string ManagerAob, int LanguageAt, int ManagerAt,
        string NamesAob, int NamesAt, int GetterAt, int PathAt,
        string GetterAob, int FoldersAt,
        string[] FieldAobs,
        string SwapAob, int SwapAt, int SwapFirst, int SwapSecond,
        int FileCount, int FileView, int FileStride,
        int TalkView, int BloodmesView, int MapId, int MapStride,
        int ViewFmg, int Size);

    private static readonly TextManagerLayout Ds2Layout = new(
        // Create: ask the language unless it is forced; new(370h); store the manager
        ManagerAob: "80 3D ?? ?? ?? ?? 00 75 0A E8 ?? ?? ?? ?? A3 ?? ?? ?? ?? 8B 75 0C 56 6A 04 68 70 03 00 00 E8 ?? ?? ?? ?? 83 C4 0C 85 C0 74 09 8B C8 E8 ?? ?? ?? ?? EB 02 33 C0 8B 4D 08 A3 ?? ?? ?? ??",
        LanguageAt: 15, ManagerAt: 57,
        // Path of file i: names[i], the language folder, "text:/Text/%s/%s.fmg"
        NamesAob: "55 8B EC 8B 45 0C 8B 0C 85 ?? ?? ?? ?? 51 E8 ?? ?? ?? ?? 8B 55 08 50 68 ?? ?? ?? ?? 52 E8",
        NamesAt: 9, GetterAt: 15, PathAt: 24,
        GetterAob: "A1 ?? ?? ?? ?? 8B 04 85 ?? ?? ?? ?? C3", FoldersAt: 8,
        // The update's walks over the files and the maps, and the search for a map's slot
        FieldAobs: new[]
        {
            "8D 7B 08 8D B3 E0 00 00 00 C7 45 F8 1A 00 00 00",
            "81 C3 A0 02 00 00 81 C7 C8 02 00 00 C7 45 F8 04 00 00 00",
            "33 C0 8D 8B E0 02 00 00 39 31 74 ?? 40 83 C1 24 83 F8 04",
        },
        SwapAob: "8B 0D ?? ?? ?? ?? 8B 49 60 85 C9 74 1A 8B 49 64 85 C9 74 13 80 79 0F 00 0F 95 C1",
        SwapAt: 2, SwapFirst: 0x60, SwapSecond: 0x64,
        FileCount: 0x1A, FileView: 0xE0, FileStride: 0x10,
        TalkView: 0x2C8, BloodmesView: 0x2D8, MapId: 0x2E0, MapStride: 0x24,
        ViewFmg: 0x8, Size: 0x370);

    private static readonly TextManagerLayout Ds2sLayout = new(
        ManagerAob: "80 3D ?? ?? ?? ?? 00 75 0B E8 ?? ?? ?? ?? 89 05 ?? ?? ?? ?? 4C 8B C3 BA 08 00 00 00 B9 10 07 00 00 E8 ?? ?? ?? ?? 48 85 C0 74 08 48 8B C8 E8 ?? ?? ?? ?? 48 89 05 ?? ?? ?? ??",
        LanguageAt: 16, ManagerAt: 54,
        NamesAob: "48 8D 35 ?? ?? ?? ?? E8 ?? ?? ?? ?? 4C 8B 0C DE 48 8D 15 ?? ?? ?? ?? 4C 8B C0",
        NamesAt: 3, GetterAt: 8, PathAt: 19,
        GetterAob: "48 63 05 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 48 8B 04 C1 C3", FoldersAt: 10,
        FieldAobs: new[]
        {
            "48 8D 79 10 4C 8D B1 D8 01 00 00",
            "FF C6 49 83 C6 20 48 83 C7 10 83 FE 1B",
            "48 8D B5 70 05 00 00 48 8D BD C0 05 00 00 41 BE 04 00 00 00",
        },
        SwapAob: "48 8B 05 ?? ?? ?? ?? 48 8B 80 A8 00 00 00 48 85 C0 74 1F 48 8B 80 C8 00 00 00 48 85 C0 74 13 44 38 78 0F",
        SwapAt: 3, SwapFirst: 0xA8, SwapSecond: 0xC8,
        FileCount: 0x1B, FileView: 0x1D0, FileStride: 0x20,
        TalkView: 0x5C0, BloodmesView: 0x5E0, MapId: 0x5F0, MapStride: 0x48,
        ViewFmg: 0x10, Size: 0x710);

    private TextManagerLayout TextLayout => Profile.PointerSize == 4 ? Ds2Layout : Ds2sLayout;

    private const string TextPath = "text:/Text/%s/%s.fmg";
    private const int MapSlots = 4;
    private const int LanguageLimit = 11;       // DS2; DS2S adds NeutralSpanish

    /// <summary>
    /// The files that stay loaded, by their DS2S index, which is their ID here. DS2 has no DCOnlyMessage, so its own
    /// indices are matched to these by name.
    /// </summary>
    private static readonly string[] TextFileNames =
    {
        "common", "IngameSystem", "keyguide", "charamaking", "talk/charaname", "MapName", "mapevent", "ingamemenu", "ItemName",
        "SimpleExplanation", "DetailedExplanation", "bofire", "npcMenu", "pluralSelect", "BloodMessageSentence",
        "BloodMessageWordCategory", "BloodMessageWord", "BloodMessageConjunction", "BonfireName", "shop", "weapontype",
        "iconHelp", "DCOnlyMessage", "win32OnlyMessage", "TitleMenu", "TitleFlow", "prologue",
    };

    private const int BloodmesFlag = 0x40000000;    // map IDs start with the area number (m50_... = 0x32......)

    private nint ButtonSwapGlobal;
    private int[] TextFileIds = Array.Empty<int>();     // by the game's file index

    /// <summary>
    /// The ID of a loose DS2 FMG: its place in <see cref="TextFileNames"/>, or for map text the map ID as the game stores it
    /// (m10_02_00_00 = 0x0A020000), with <see cref="BloodmesFlag"/> for bloodmes. -1 for text the reloader can't send
    /// (regulation, staffroll).
    /// </summary>
    public static int TextIdOf(string folder, string filename)
    {
        folder = (folder ?? "").Replace('\\', '/').TrimEnd('/');
        filename ??= "";

        var kind = folder[(folder.LastIndexOf('/') + 1)..].ToLowerInvariant();

        if (kind is "talk" or "bloodmes")
        {
            var parts = filename.Split('_');

            if (parts.Length == 4 && parts[0].Length == 3 && parts[0][0] is 'm' or 'M')
            {
                parts[0] = parts[0][1..];
                var id = 0;

                foreach (var part in parts)
                {
                    if (!byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
                        return -1;
                    id = (id << 8) | value;
                }

                return id is >= 0 and < BloodmesFlag ? kind == "talk" ? id : id | BloodmesFlag : -1;
            }

            filename = $"{kind}/{filename}";
        }

        return Array.FindIndex(TextFileNames, n => string.Equals(n, filename, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>An FMG ID to show: a DS2 map's as its name (m10_02), any other as the number</summary>
    public string IdLabel(int id)
    {
        if (Profile?.Layout is not MessageLayout.LooseText || id < TextFileNames.Length)
            return $"{id}";

        return $"m{(id & ~BloodmesFlag) >> 24:00}_{(id >> 16) & 0xFF:00}";
    }

    /// <summary>An address in matched code: absolute in 32-bit code, relative to the end of the field in 64-bit</summary>
    private nint CodeAddress(nint site, byte[] bytes, int at) => Profile.PointerSize == 4
        ? Pointer32(bytes, at)
        : site + at + 4 + BitConverter.ToInt32(bytes, at);

    /// <summary>
    /// DS2 and DS2S: finds the text manager, the language with its folders, the file names, and the button swap setting
    /// (FmgReloadAob resolve-32 does the same on the exes)
    /// </summary>
    private bool ResolveLooseText(out string error)
    {
        var layout = TextLayout;

        bool Fail(string part, out string message)
        {
            message = LOC.Get("TEXT_FmgReloader_State_Version", part);
            return false;
        }

        var managers = Link.ScanWith(layout.ManagerAob);
        if (managers.Count != 1)
            return Fail($"TextManager {managers.Count}", out error);

        foreach (var aob in layout.FieldAobs)
        {
            if (Link.Scan(aob).Count != 1)
                return Fail("TextManager layout", out error);
        }

        var names = Link.ScanWith(layout.NamesAob);
        if (names.Count != 1 || Link.ReadUnicode(CodeAddress(names[0].At, names[0].Bytes, layout.PathAt), 64) != TextPath)
            return Fail($"text names {names.Count}", out error);

        var getter = names[0].At + layout.GetterAt + 4 + BitConverter.ToInt32(names[0].Bytes, layout.GetterAt);
        if (!Link.Matches(getter, layout.GetterAob))
            return Fail("language getter", out error);

        var swaps = Link.ScanWith(layout.SwapAob).Select(s => CodeAddress(s.At, s.Bytes, layout.SwapAt)).Distinct().ToList();
        if (swaps.Count != 1)
            return Fail($"button swap {swaps.Count}", out error);

        string TableString(nint table, int index) => Link.ReadUnicode(ReadPointer(table + index * Profile.PointerSize), 64);

        var folders = CodeAddress(getter, Link.ReadBytes(getter, layout.GetterAob.Split(' ').Length), layout.FoldersAt);
        var files = CodeAddress(names[0].At, names[0].Bytes, layout.NamesAt);
        var languageCount = Profile.PointerSize == 4 ? LanguageLimit : LanguageLimit + 1;

        TextFileIds = Enumerable.Range(0, layout.FileCount)
            .Select(i => TableString(files, i))
            .Select(n => Array.FindIndex(TextFileNames, t => string.Equals(t, n, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        if (TextFileIds.Any(id => id < 0))
            return Fail("text names", out error);

        LanguageFolders = Enumerable.Range(0, languageCount).Select(i => TableString(folders, i)).ToArray();
        LanguageIndexAddr = CodeAddress(managers[0].At, managers[0].Bytes, layout.LanguageAt);
        ButtonSwapGlobal = swaps[0];
        RepoGlobal = CodeAddress(managers[0].At, managers[0].Bytes, layout.ManagerAt);

        error = "";
        return true;
    }

    /// <summary>
    /// A loaded FMG of the text manager. View is the address of the manager's pointer to the resource's view of its buffer;
    /// the FMG pointer that lookups read is right after it.
    /// </summary>
    private record struct TextSlot(int Id, nint View, nint Fmg);

    /// <summary>The FMGs the text manager holds now; empty before the game created it</summary>
    private List<TextSlot> ReadTextSlots()
    {
        var slots = new List<TextSlot>();
        var manager = ReadPointer(RepoGlobal);
        if (manager == 0)
            return slots;

        var layout = TextLayout;
        var bytes = Link.ReadBytes(manager, layout.Size);

        void Add(int id, int view)
        {
            var at = view + Profile.PointerSize;
            var fmg = Profile.PointerSize == 4 ? Pointer32(bytes, at) : (nint)BitConverter.ToInt64(bytes, at);

            if (fmg != 0)
                slots.Add(new TextSlot(id, manager + view, fmg));
        }

        for (var i = 0; i < layout.FileCount; i++)
            Add(TextFileIds[i], layout.FileView + i * layout.FileStride);

        for (var i = 0; i < MapSlots; i++)
        {
            var map = BitConverter.ToInt32(bytes, layout.MapId + i * layout.MapStride);
            if (map is < 0 or >= BloodmesFlag)          // -1: free
                continue;

            Add(map, layout.TalkView + i * layout.MapStride);
            Add(map | BloodmesFlag, layout.BloodmesView + i * layout.MapStride);
        }

        return slots;
    }

    /// <summary>
    /// Whether the game shows cancel and confirm the other way round. It then swaps the two button characters in every FMG
    /// it loads, so what we send needs the same.
    /// </summary>
    private bool ButtonsSwapped()
    {
        var address = ReadPointer(ButtonSwapGlobal);

        if (address != 0)
            address = ReadPointer(address + TextLayout.SwapFirst);
        if (address != 0)
            address = ReadPointer(address + TextLayout.SwapSecond);

        return address != 0 && Link.ReadBytes(address + 0xF, 1)[0] != 0;
    }

    /// <summary>
    /// Swaps the characters U+2472 and U+2473 in a version 1 FMG's strings, given where its string offset table starts.
    /// Returns where the strings start (the length when there are none).
    /// </summary>
    private static int SwapButtons(byte[] fmg, int table)
    {
        var start = fmg.Length;
        var count = BitConverter.ToInt32(fmg, 0x10);

        for (var i = 0; i < count && table + i * 4 + 4 <= fmg.Length; i++)
        {
            var offset = BitConverter.ToInt32(fmg, table + i * 4);
            if (offset > 0)
                start = Math.Min(start, offset);
        }

        for (var i = start; i + 2 <= fmg.Length; i += 2)
        {
            // 72 24 and 73 24
            if (fmg[i + 1] == 0x24 && fmg[i] is 0x72 or 0x73)
                fmg[i] ^= 1;
        }

        return start;
    }

    // The game's own buffers that this batch replaced: the view pointer, the view, and the buffer
    private readonly List<(nint ViewAddress, nint View, nint Fmg, bool Swapped)> ReplacedGameTexts = new();

    private ReloadResult ReloadLooseText(SendItem item)
    {
        var slots = ReadTextSlots();
        if (slots.Count == 0)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_State_Not_Loaded"), DateTime.Now);

        var slot = slots.FirstOrDefault(s => s.Id == item.Id);
        if (slot.Fmg == 0)
            return new(item.Label, ReloadOutcome.NotFound, LOC.Get("TEXT_FmgReloader_Problem_Text_Not_Loaded", item.Label), DateTime.Now);

        if (CheckOldFmg(item, slot.Fmg, out var oldSize) is { } problem)
            return problem;

        var bytes = item.Bytes.ToArray();
        var table = BitConverter.ToInt32(bytes, 0x14);
        var swapped = ButtonsSwapped();

        if (swapped)
            SwapButtons(bytes, table);

        var block = Link.Alloc(bytes.Length);
        if (block == 0 || (Profile.PointerSize == 4 && block + bytes.Length > uint.MaxValue))
        {
            Link.Free(block);
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Alloc_Failed"), DateTime.Now);
        }

        if (Profile.PointerSize == 4)
            BitConverter.GetBytes((uint)(block + table)).CopyTo(bytes, 0x14);

        Link.WriteBytes(block, bytes);

        var view = ReadPointer(slot.View);
        var isGameText = view != 0 && ReadPointer(view + TextLayout.ViewFmg) == slot.Fmg;

        // One aligned store; a lookup reads the old pointer or the new one
        var pointer = slot.View + Profile.PointerSize;
        Link.WriteBytes(pointer, Profile.PointerSize == 4 ? BitConverter.GetBytes((uint)block) : BitConverter.GetBytes((long)block));

        if (ReadPointer(pointer) != block)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Check_Failed", item.Label), DateTime.Now);

        Replaced[item.Id] = block;

        // The game still owns its own buffer; only blocks of ours stay behind
        if (isGameText)
            ReplacedGameTexts.Add((slot.View, view, slot.Fmg, swapped));
        else
            Interlocked.Add(ref keptBytes, Math.Max(0, oldSize));

        Smithbox.Log(typeof(FmgReloader),
            $"[Text Editor] Reloaded FMG {item.Label} in game: {bytes.Length} bytes at 0x{block:X}, was 0x{slot.Fmg:X} ({oldSize} bytes, {(isGameText ? "the game's" : "sent before")}); buttons swapped: {swapped}.");
        return new(item.Label, ReloadOutcome.Reloaded, LOC.Get("TEXT_FmgReloader_Reload_Done", item.Label), DateTime.Now);
    }

    /// <summary>
    /// Undoes the game's changes to the buffers a batch replaced (the +14 pointer, the swapped buttons), as the game does
    /// when it lets go of a file: it would otherwise apply them twice if it uses the file again.
    /// </summary>
    private void RestoreGameTexts()
    {
        if (ReplacedGameTexts.Count == 0)
            return;

        // Lookups that already had the old pointer are done by then
        Thread.Sleep(100);

        // Each entry leaves the list before it is undone: the button swap is a toggle, so an entry
        // must never be undone twice, even when a read or write below throws
        while (ReplacedGameTexts.Count > 0)
        {
            var (viewAddress, view, fmg, swapped) = ReplacedGameTexts[^1];
            ReplacedGameTexts.RemoveAt(ReplacedGameTexts.Count - 1);

            // Unloaded meanwhile: nothing of ours to restore
            if (ReadPointer(viewAddress) != view || ReadPointer(view + TextLayout.ViewFmg) != fmg)
                continue;

            var header = Link.ReadBytes(fmg, 0x18);
            var table = (long)BitConverter.ToUInt32(header, 0x14);

            if (Profile.PointerSize == 4 && table > fmg)
            {
                table -= fmg;
                Link.WriteBytes(fmg + 0x14, BitConverter.GetBytes((uint)table));
            }

            if (swapped)
            {
                var bytes = Link.ReadBytes(fmg, BitConverter.ToInt32(header, 4));
                var start = SwapButtons(bytes, (int)table);

                if (start < bytes.Length)
                    Link.WriteBytes(fmg + start, bytes[start..]);
            }
        }
    }
}
