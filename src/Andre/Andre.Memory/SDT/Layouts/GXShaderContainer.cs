using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXUT::GXShaderContainer</summary>
[GameClass("GXUT::GXShaderContainer", Vtable = 0x3246740, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXShaderContainer
{
    [FieldOffset(0x0)]
    public IGXShaderRepository Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
