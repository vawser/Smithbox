using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletFlyState. Its size isn't known: the struct ends at the last field found. The flying phase of a bullet</summary>
[GameClass("CS::CSBulletFlyState", Vtable = 0x2C07538)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A)]
public unsafe struct CSBulletFlyState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x29)]
    public byte Unk_29;
}
