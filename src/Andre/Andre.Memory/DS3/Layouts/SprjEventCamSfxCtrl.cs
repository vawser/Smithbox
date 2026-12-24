using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventCamSfxCtrl</summary>
[GameClass("NS_SPRJ::SprjEventCamSfxCtrl", Vtable = 0x278D358, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjEventCamSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
