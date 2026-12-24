using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PlayerIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::PlayerIns", Vtable = 0x13251F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x96B)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x570)]
    public uint Unk_570;

    [FieldOffset(0x578)]
    public ulong Unk_578;

    [FieldOffset(0x580)]
    public ulong Unk_580;

    /// <summary>Points to a NS_FRPG::ReplayRecorder</summary>
    [FieldOffset(0x7A0)]
    public nint ReplayRecorder;

    [FieldOffset(0x7A8)]
    public byte Unk_7A8;

    [FieldOffset(0x7B0)]
    public float Unk_7B0;

    [FieldOffset(0x7B4)]
    public float Unk_7B4;

    [FieldOffset(0x7B8)]
    public ulong Unk_7B8;

    [FieldOffset(0x7C0)]
    public ulong Unk_7C0;

    [FieldOffset(0x7C8)]
    public ulong Unk_7C8;

    [FieldOffset(0x7D0)]
    public byte Unk_7D0;

    [FieldOffset(0x7D4)]
    public float Unk_7D4;

    [FieldOffset(0x7D8)]
    public ulong Unk_7D8;

    [FieldOffset(0x7E0)]
    public ulong Unk_7E0;

    [FieldOffset(0x7E8)]
    public ulong Unk_7E8;

    [FieldOffset(0x7F0)]
    public ulong Unk_7F0;

    [FieldOffset(0x7F8)]
    public ulong Unk_7F8;

    [FieldOffset(0x800)]
    public ulong Unk_800;

    [FieldOffset(0x808)]
    public uint Unk_808;

    [FieldOffset(0x80C)]
    public uint Unk_80C;

    [FieldOffset(0x810)]
    public uint Unk_810;

    [FieldOffset(0x814)]
    public uint Unk_814;

    [FieldOffset(0x818)]
    public uint Unk_818;

    [FieldOffset(0x81C)]
    public uint Unk_81C;

    [FieldOffset(0x820)]
    public ulong Unk_820;

    [FieldOffset(0x834)]
    public float Unk_834;

    [FieldOffset(0x838)]
    public byte Unk_838;

    [FieldOffset(0x839)]
    public byte Unk_839;

    [FieldOffset(0x840)]
    public ulong Unk_840;

    [FieldOffset(0x848)]
    public ulong Unk_848;

    [FieldOffset(0x850)]
    public ulong Unk_850;

    [FieldOffset(0x858)]
    public ulong Unk_858;

    [FieldOffset(0x878)]
    public ulong Unk_878;

    [FieldOffset(0x8B0)]
    public float Unk_8B0;

    [FieldOffset(0x930)]
    public Vector4 Unk_930;

    [FieldOffset(0x940)]
    public byte Unk_940;

    [FieldOffset(0x944)]
    public uint Unk_944;

    [FieldOffset(0x948)]
    public byte Unk_948;

    [FieldOffset(0x949)]
    public byte Unk_949;

    [FieldOffset(0x94C)]
    public uint Unk_94C;

    [FieldOffset(0x964)]
    public byte Unk_964;

    [FieldOffset(0x965)]
    public byte Unk_965;

    [FieldOffset(0x966)]
    public byte Unk_966;

    [FieldOffset(0x96A)]
    public byte Unk_96A;
}
