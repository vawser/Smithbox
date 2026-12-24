using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXUT::GXShaderContainer</summary>
[GameClass("GXUT::GXShaderContainer", Vtable = 0x2F1BF88, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXShaderContainer
{
    [FieldOffset(0x0)] public IGXShaderRepository Base;
    [FieldOffset(0x20)] public ulong Unk_20;
}
