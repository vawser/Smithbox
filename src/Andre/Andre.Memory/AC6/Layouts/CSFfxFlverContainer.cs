using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFfxFlverContainer</summary>
[GameClass("CS::CSFfxFlverContainer", Vtable = 0x3A90060, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSFfxFlverContainer
{
    [FieldOffset(0x0)]
    public GXFfxFlverContainer Base;
}
