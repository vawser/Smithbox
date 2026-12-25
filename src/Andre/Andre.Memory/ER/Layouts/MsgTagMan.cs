using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsgTagManImp</summary>
[GameClass("CS::MsgTagManImp", Vtable = 0x2BAFE08, Size = 0x67D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x67D8)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 2526654; address passed as rcx to 2520290.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); returned by D1A4D0; passed as rcx to 251FE40.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x90)]
    public uint Unk_90;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x5890)]
    public ulong Unk_5890;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x58A8)]
    public ulong Unk_58A8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x67C8)]
    public ulong Unk_67C8;
}
