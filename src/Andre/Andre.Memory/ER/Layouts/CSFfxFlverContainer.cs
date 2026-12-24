using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFfxFlverContainer</summary>
[GameClass("CS::CSFfxFlverContainer", Vtable = 0x2B7CB78, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSFfxFlverContainer
{
    [FieldOffset(0x0)]
    public GXFfxFlverContainer Base;
}
