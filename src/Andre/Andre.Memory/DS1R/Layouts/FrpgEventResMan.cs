using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgEventResManImp</summary>
[GameClass("NS_FRPG::FrpgEventResManImp", Vtable = 0x13F9798, Size = 0x6F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6F0)]
public unsafe struct FrpgEventResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x6E8)]
    public ulong Unk_6E8;
}
