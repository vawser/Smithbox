using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MsgTagManImp</summary>
[GameClass("CS::MsgTagManImp", Vtable = 0x3AF6308, Size = 0x1158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1158)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 307E248.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: returned by 157ED90 virtual CS::MsgTagManImp[10].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 157EDD0 virtual CS::MsgTagManImp[18].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); passed as rdx to 3093414.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x440)]
    public ulong Unk_440;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x1140)]
    public byte Unk_1140;
}
