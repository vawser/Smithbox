using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSArenaServerInterface. Its size isn't known: the struct ends at the last field found. Arena matches as the server sees them: the kind of match, its settings and its result</summary>
[GameClass("CSArenaServerInterface")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x408)]
public unsafe struct CSArenaServerInterface
{
    /// <summary>Not named yet. Seen: passed as rdx to 1160560.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +38 (UInt32).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: address passed as rcx to 1153C10; tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 11541B0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with argument r8; compared with CSArenaServerInterface+40; passed as rcx to 11541B0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 11542E0; compared with argument r9; compared with CSArenaServerInterface+38.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+70; points to an object: reads its +0 (UInt32); add 4.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+68; compared with a calculation with CSArenaServerInterface+68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+88; points to an object: reads its +0 (UInt32); add 4.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+80; compared with a calculation with CSArenaServerInterface+80.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+F8; points to an object: reads its +0 (UInt32); add 4.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with a calculation with CSArenaServerInterface+F0; compared with CSArenaServerInterface+F0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+110; points to an object: reads its +0 (UInt32); add 4.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+108; compared with a calculation with CSArenaServerInterface+108.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x124)]
    public uint Unk_124;

    /// <summary>How far the arena match is: 0 none, 1 set up or running, 2 prepared.</summary>
    [FieldOffset(0x160)]
    [Source("1158DD0 sets 2 when a match is prepared, 114BA90 sets 1, 114BB70 (_STEP_End) sets 0; 114C0A0 (_STEP_MatchingWait) waits for 2")]
    public byte MatchPhase;

    /// <summary>Kind of arena match: 0 one-on-one, 1 team match, 2 custom room.</summary>
    [FieldOffset(0x161)]
    [Source("1158DD0 stores it; 114C200 makes the one-on-one match 1125050 at 0 and the team match 1118E20 at 1, the room 1143CC0 uses 2")]
    public byte MatchType;

    /// <summary>Seconds the current frame took.</summary>
    [FieldOffset(0x170)]
    [Source("11606F0 stores its time step each frame")]
    public float FrameTime;

    /// <summary>Not named yet. Seen: returned by 115DCB0; asked for through 115DCB0 by AFD000; set to 0.</summary>
    [FieldOffset(0x174)]
    public ushort Unk_174;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x178)]
    public float Unk_178;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+288; points to an object: reads its +68 (UInt64); points to an object: reads its +80 (UInt64).</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+280; sub CSArenaServerInterface+280.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: copied to CSArenaServerInterface+3E8; returned by 115D960; passed as xmm0 to AF9A80.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+2A8; points to an object: reads its +0 (UInt32); address passed as rcx to 1166AA0.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: compared with a calculation with CSArenaServerInterface+2A0; compared with CSArenaServerInterface+2A0; passed as r8 to 1166AA0.</summary>
    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+2A8; set to 0.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (UInt32); returned by 1158A10; address passed as rcx to EB9750.</summary>
    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Not named yet. Seen: returned by 1158A10; add 4; tested for 0.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+2C8.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x368)]
    public byte Unk_368;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x370)]
    public byte Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Not named yet. Seen: passed as rcx to 11312C0; set to 3.</summary>
    [FieldOffset(0x3C2)]
    public byte Unk_3C2;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 11203E0.</summary>
    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+400; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    /// <summary>Not named yet. Seen: compared with CSArenaServerInterface+3F8; passed as rdx to 11203E0; passed as r9 to 11246E0.</summary>
    [FieldOffset(0x400)]
    public ulong Unk_400;
}
