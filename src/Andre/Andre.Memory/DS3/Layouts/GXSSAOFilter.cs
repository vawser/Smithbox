using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x3D5CED8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x248)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public GXRenderToTexture GXRenderToTexture;
    [FieldOffset(0xB0)] public GXRenderToTexture GXRenderToTexture_B0;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x240)] public ulong Unk_240;
}
