using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLContentFormat. How the save file is built: its name, what it holds and how large each part is</summary>
[GameClass("SaveLoad2::SLContentFormat", Vtable = 0x4199CD8, Size = 0x278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x278)]
public unsafe struct SLContentFormat
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Name of the save file without its extension</summary>
    [FieldOffset(0x8)]
    [Source("the game's set-up 173FD40 stores AC6 in it through 2EF71D0")]
    public DLString BaseName;

    /// <summary>1 once BaseName was set; the top bit means not set</summary>
    [FieldOffset(0x38)]
    [Source("constructor 2EF57D0 stores 80000000h, 2EF71D0 stores 1 with the name")]
    public uint BaseNameState;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 2EF53B0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>For each content of the file, a number that is 1 if the content is used</summary>
    [FieldOffset(0x58)]
    [Source("2EF70A0 stores 1 for a content; 2EF6870 compares two formats by them")]
    public nint ContentStates;

    /// <summary>End of the entries in ContentStates</summary>
    [FieldOffset(0x60)]
    [Source("2EF70A0 takes the difference to ContentStates as the number of contents")]
    public nint ContentStatesEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 2EF5490.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>For each content of the file, its size in bytes as a 64-bit number</summary>
    [FieldOffset(0x78)]
    [Source("2EF70A0 stores the size of a content, for which 173FD40 passes the table read by 173E060")]
    public nint ContentSizes;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Extension of the save file</summary>
    [FieldOffset(0xD8)]
    [Source("constructor 2EF57D0 stores .sl2 in it")]
    public DLString Extension;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 2EF53B0.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: used in sub with SaveLoad2::SLContentFormat+168; tested for 0; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 2EF5490.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 2EF53B0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: used in sub with SaveLoad2::SLContentFormat+1A8; tested for 0; set to 0.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: set to the result of 2EF7DA0; points to a table of 4-byte steps (UInt32); passed as rcx to 306D980.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF6020.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: passed as rdx to 306E810; used in sub with SaveLoad2::SLContentFormat+238; tested for 0.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF6020.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: passed as rdx to 306E810; used in sub with SaveLoad2::SLContentFormat+260; tested for 0.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;
}
