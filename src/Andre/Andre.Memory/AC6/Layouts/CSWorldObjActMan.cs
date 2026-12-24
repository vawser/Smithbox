using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldObjActMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldObjActMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4761)]
public unsafe struct CSWorldObjActMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x4580)]
    public ulong Unk_4580;

    [FieldOffset(0x46D0)]
    public int Unk_46D0;

    [FieldOffset(0x4738)]
    public ulong Unk_4738;

    [FieldOffset(0x4748)]
    public float Unk_4748;

    [FieldOffset(0x4758)]
    public float Unk_4758;

    [FieldOffset(0x4760)]
    public byte Unk_4760;
}
