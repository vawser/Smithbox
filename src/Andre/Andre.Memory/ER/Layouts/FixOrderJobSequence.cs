using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FixOrderJobSequence</summary>
[GameClass("CS::FixOrderJobSequence", Vtable = 0x2AADEE8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FixOrderJobSequence
{
    [FieldOffset(0x0)] public DLReferenceCountObject Base;
    [FieldOffset(0x60)] public ulong Unk_60;
}
