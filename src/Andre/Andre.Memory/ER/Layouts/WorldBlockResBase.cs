using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockResBase. Start of the files of one map block</summary>
[GameClass("CS::WorldBlockResBase", Vtable = 0x2A7C430, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct WorldBlockResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block.</summary>
    [FieldOffset(0x8)]
    [Source("63E2C0 and 6645F0 read the map ID (+34) through it")]
    public nint BlockInfo;

    /// <summary>Not named yet. Seen: passed as rcx to B30CE0; passed as rcx to E1D770; passed as rcx to B30EE0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 0; compared with 1; returned by 615900.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;

    /// <summary>Not named yet. Seen: compared with Ah; tested for 0.</summary>
    [FieldOffset(0x35)]
    public byte Unk_35;

    /// <summary>The block's map file (MSB).</summary>
    [FieldOffset(0x40)]
    [Source("616640 loads it with 1F3560 (MsbFileCap); 6645F0 sets nothing up while it is null")]
    public nint MsbFile;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;
}
