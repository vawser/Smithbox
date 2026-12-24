using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MoBankMan</summary>
[GameClass("NS_FRPG::MoBankMan", Vtable = 0x13467C0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct MoBankMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
