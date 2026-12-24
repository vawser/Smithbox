using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldPointManImp</summary>
[GameClass("NS_SPRJ::WorldPointManImp", Vtable = 0x27E6708, Size = 0xBD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBD0)]
public unsafe struct WorldPointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public int Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0xBC0)]
    public ulong Unk_BC0;
}
