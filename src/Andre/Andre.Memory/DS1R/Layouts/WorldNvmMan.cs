using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldNvmManImpl</summary>
[GameClass("NS_FRPG::WorldNvmManImpl", Vtable = 0x13962C0, Size = 0x18E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18E0)]
public unsafe struct WorldNvmMan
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

    [FieldOffset(0x17E8)]
    public ObjActCtrl* ObjActCtrl;

    [FieldOffset(0x17F0)]
    public ulong Unk_17F0;

    [FieldOffset(0x1818)]
    public ulong Unk_1818;

    [FieldOffset(0x1820)]
    public ulong Unk_1820;

    [FieldOffset(0x1828)]
    public ulong Unk_1828;

    [FieldOffset(0x1838)]
    public ulong Unk_1838;

    [FieldOffset(0x1840)]
    public ulong Unk_1840;

    [FieldOffset(0x18C8)]
    public ulong Unk_18C8;

    [FieldOffset(0x18D0)]
    public byte Unk_18D0;
}
