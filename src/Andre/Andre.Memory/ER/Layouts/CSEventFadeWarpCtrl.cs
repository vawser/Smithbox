using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventFadeWarpCtrl</summary>
[GameClass("CS::CSEventFadeWarpCtrl", Vtable = 0x2A78408, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSEventFadeWarpCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSEventFadeWarpCtrl Base;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xC6)] public byte Unk_C6;
}
