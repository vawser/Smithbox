using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSScreenModeCtrl</summary>
[GameClass("NS_SPRJ::CSScreenModeCtrl", Vtable = 0x2BD00D0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSScreenModeCtrl Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
