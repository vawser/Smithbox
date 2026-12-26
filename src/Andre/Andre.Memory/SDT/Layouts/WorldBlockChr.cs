using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockChr. Characters of one map block</summary>
[GameClass("NS_SPRJ::WorldBlockChr", Vtable = 0x2A2EB10, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct WorldBlockChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor A3F8A0 stores its argument; the unload A43690 reads the block index from it")]
    public nint BlockInfo;

    /// <summary>Number of characters in Chrs</summary>
    [FieldOffset(0x80)]
    [Source("A083B0 stores the number of enemies in the map file, A08A30 walks Chrs up to it")]
    public int ChrCount;

    /// <summary>Entries of the characters of the block, each starting with the character</summary>
    [FieldOffset(0x88)]
    [Source("A083B0 makes it with 38h bytes for each character; A08A30 frees it")]
    public nint Chrs;

    /// <summary>Number of characters already destroyed while the block unloads</summary>
    [FieldOffset(0x90)]
    [Source("A08AF0 destroys 30 characters at a time and stores how far it came")]
    public int UnloadedChrCount;

    /// <summary>Number of generators in the block</summary>
    [FieldOffset(0x98)]
    [Source("A40FC0 and the unload A43690 walk Generators up to it")]
    public int GeneratorCount;

    /// <summary>Objects that make enemies again and again, as placed in the map</summary>
    [FieldOffset(0xA0)]
    [Source("A42C70 asserts m_generatorArray for its entries; A43690 destroys them")]
    public nint Generators;

    /// <summary>Number of entries in EntityIdMap</summary>
    [FieldOffset(0xA8)]
    [Source("A42C70 stores the number of entries it made; A42C10 searches up to it")]
    public int EntityIdMapCount;

    /// <summary>Pairs of an event entity ID and the handle of its character, sorted by entity ID, 8 bytes each</summary>
    [FieldOffset(0xB0)]
    [Source("A42C70 fills it from the table its assertion calls worldChrIdxLookUpByEventEntityId; A42C10 finds an entry by halves")]
    public nint EntityIdMap;

    /// <summary>The map file the characters are made from while the block loads</summary>
    [FieldOffset(0xC0)]
    [Source("A412E0 stores its argument, from which A083B0 reads the number of enemies; A40D20 and the unload clear it")]
    public nint MapFile;

    /// <summary>Number of the character that is made next while the block loads</summary>
    [FieldOffset(0xD4)]
    [Source("A412E0 starts it at 0; A41360 makes the next 10 or 600 characters from here and adds that number")]
    public int NextChrIndex;

    /// <summary>Entry of the block in the debug menu</summary>
    [FieldOffset(0xD8)]
    [Source("A3FDC0 takes it out of the debug menu and clears it")]
    public nint DebugMenuNode;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
