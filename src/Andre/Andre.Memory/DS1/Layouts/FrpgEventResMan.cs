using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgEventResManImp</summary>
[GameClass("NS_FRPG::FrpgEventResManImp", Vtable = 0xDDC948, Size = 0x378)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x378)]
public unsafe struct FrpgEventResMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x244)]
    public uint Unk_244;

    [FieldOffset(0x374)]
    public uint Unk_374;
}
