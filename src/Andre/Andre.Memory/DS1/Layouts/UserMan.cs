using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::UserManImp</summary>
[GameClass("NS_FRPG::UserManImp", Vtable = 0xD65734, Size = 0x2C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct UserMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
