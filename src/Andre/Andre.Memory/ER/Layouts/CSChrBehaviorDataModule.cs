using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorDataModule</summary>
[GameClass("CS::CSChrBehaviorDataModule", Vtable = 0x2A37338, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct CSChrBehaviorDataModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x1D8)] public long Unk_1D8;
    [FieldOffset(0x318)] public ulong Unk_318;
}
