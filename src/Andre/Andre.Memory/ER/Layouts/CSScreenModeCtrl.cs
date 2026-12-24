using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScreenModeCtrl</summary>
[GameClass("CS::CSScreenModeCtrl", Vtable = 0x2C028B8, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSScreenModeCtrl Base;
}
