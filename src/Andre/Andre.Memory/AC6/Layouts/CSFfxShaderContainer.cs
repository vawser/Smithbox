using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFfxShaderContainer</summary>
[GameClass("CS::CSFfxShaderContainer", Vtable = 0x3A90268, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFfxShaderContainer
{
    [FieldOffset(0x0)]
    public GXShaderContainer Base;
}
