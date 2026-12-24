using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBoneMoveModule</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x2C10860, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x74)] public uint Unk_74;
}
