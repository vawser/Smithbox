using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFfxShaderContainer</summary>
[GameClass("CS::CSFfxShaderContainer", Vtable = 0x2C95AE8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFfxShaderContainer
{
    [FieldOffset(0x0)]
    public GXShaderContainer Base;

    /// <summary>Not named yet. Seen: returned by CC8510 virtual CS::CSFfxShaderContainer[8]; set to 0.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;
}
