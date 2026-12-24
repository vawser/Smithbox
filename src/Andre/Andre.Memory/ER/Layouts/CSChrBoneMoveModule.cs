using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBoneMoveModule</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x2A39858, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
}
