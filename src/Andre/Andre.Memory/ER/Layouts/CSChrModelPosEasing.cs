using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModelPosEasing</summary>
[GameClass("CS::CSChrModelPosEasing", Vtable = 0x2A316F8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrModelPosEasing
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x40)] public float Unk_40;
}
