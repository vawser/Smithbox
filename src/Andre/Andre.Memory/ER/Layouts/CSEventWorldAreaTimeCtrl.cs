using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventWorldAreaTimeCtrl</summary>
[GameClass("CS::CSEventWorldAreaTimeCtrl", Vtable = 0x2A7B2E8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSEventWorldAreaTimeCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSEventWorldAreaTimeCtrl Base;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xE0)] public byte Unk_E0;
    [FieldOffset(0xED)] public byte Unk_ED;
    [FieldOffset(0xEE)] public byte Unk_EE;
    [FieldOffset(0xEF)] public byte Unk_EF;
}
