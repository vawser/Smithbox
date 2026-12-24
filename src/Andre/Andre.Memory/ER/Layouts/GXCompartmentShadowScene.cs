using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXCompartmentShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXCompartmentShadowScene", Vtable = 0x303CAB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1200)]
public unsafe struct GXCompartmentShadowScene
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public GXShadowMap GXShadowMap;
    [FieldOffset(0x5B0)] public GXViewVolume GXViewVolume;
    [FieldOffset(0xCB0)] public ushort Unk_CB0;
    [FieldOffset(0x11F0)] public ulong Unk_11F0;
    [FieldOffset(0x11F8)] public ulong Unk_11F8;
}
