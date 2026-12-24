using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFfxShaderContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFfxShaderContainer", Vtable = 0x2C95AE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct CSFfxShaderContainer
{
    [FieldOffset(0x0)]
    public GXShaderContainer Base;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
