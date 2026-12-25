using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMsbPointMan. Its size isn't known: the struct ends at the last field found. Holds the MSB points (regions) of the loaded maps</summary>
[GameClass("CSMsbPointMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1620)]
public unsafe struct MsbPointMan
{
    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x0)]
    [Source("15710A0 and 155ECE0 look a map block up through it (B7EBB0)")]
    public WorldInfo* WorldRes;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5A5E470.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Tree of the points read from the map files.</summary>
    [FieldOffset(0x10)]
    [Source("1571BD0 adds each point of a loaded map file, 1571E90 finds a point in this tree and destroys it, 15723F0 does so for all points of a map that goes")]
    public nint MapPoints;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5A5E470.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Second tree of points, searched after the first one. Nothing that fills it was found.</summary>
    [FieldOffset(0x28)]
    [Source("1571690 and 1571860 search this tree after the one before it, 1571E90 finds a point in it (+28 of the entries) and destroys it")]
    public nint OtherPoints;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1575C90.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Tree of all points by their type in the map file.</summary>
    [FieldOffset(0x40)]
    [Source("1571E90 asks for the type of the point (155EB80) and looks it up in this tree, 15723F0 removes a map's points")]
    public nint PointsByType;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1575230.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Tree that leads from the named parts of a point back to the point.</summary>
    [FieldOffset(0x58)]
    [Source("1574830 looks up each of the eight parts a point names in this tree, by map and number")]
    public nint PointLinks;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1254280.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Tree of the maps whose points are here, by map ID.</summary>
    [FieldOffset(0x70)]
    [Source("15710A0 walks it and takes the map ID of each entry (+1C), 15723F0 looks up the map that goes")]
    public nint LoadedMaps;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: compared with CSMsbPointMan+D0; compared with a calculation with CSMsbPointMan+D0; passed as rcx to 306D980.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: compared with CSMsbPointMan+C8; points to a table of 1-byte steps (UInt16); compared with a calculation with CSMsbPointMan+C8.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1576150.</summary>
    [FieldOffset(0x15E0)]
    public ulong Unk_15E0;

    /// <summary>Not named yet. Seen: compared with ; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x15E8)]
    public ulong Unk_15E8;

    [FieldOffset(0x15F8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
