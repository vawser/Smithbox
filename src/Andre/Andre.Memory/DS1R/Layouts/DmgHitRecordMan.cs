using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DmgHitRecordManImp</summary>
[GameClass("NS_FRPG::DmgHitRecordManImp", Vtable = 0x13376D8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
