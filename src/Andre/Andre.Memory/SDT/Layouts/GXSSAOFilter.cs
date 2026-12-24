using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x324CEF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public GXRenderToTexture GXRenderToTexture;
    [FieldOffset(0x98)] public GXRenderToTexture GXRenderToTexture_98;
    [FieldOffset(0x258)] public ulong Unk_258;
}
