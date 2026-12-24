using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventWorldAreaTimeCtrl</summary>
[GameClass("CS::CSEventWorldAreaTimeCtrl", Vtable = 0x2C2E7C0, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSEventWorldAreaTimeCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSEventWorldAreaTimeCtrl Base;
    [FieldOffset(0xEF)] public byte Unk_EF;
    [FieldOffset(0xF0)] public byte Unk_F0;
}
