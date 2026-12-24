using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrGrassHitModule</summary>
[GameClass("CS::CSChrGrassHitModule", Vtable = 0x2C12250, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrGrassHitModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public FD4Time FD4Time;
}
