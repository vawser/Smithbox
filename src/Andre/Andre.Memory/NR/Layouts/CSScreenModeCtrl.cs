using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScreenModeCtrl</summary>
[GameClass("CS::CSScreenModeCtrl", Vtable = 0x2CDC548, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSScreenModeCtrl Base;
    [FieldOffset(0xA8)] public uint Unk_A8;
    [FieldOffset(0xAC)] public uint Unk_AC;
    [FieldOffset(0xB0)] public uint Unk_B0;
}
