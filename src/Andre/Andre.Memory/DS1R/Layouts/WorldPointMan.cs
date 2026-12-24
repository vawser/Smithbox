using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldPointManImp</summary>
[GameClass("NS_FRPG::WorldPointManImp", Vtable = 0x1344420, Size = 0x9E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9E0)]
public unsafe struct WorldPointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public int Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x9D8)]
    public ulong Unk_9D8;
}
