using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x303CDE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public GXRenderToTexture GXRenderToTexture;
    [FieldOffset(0x98)] public GXRenderToTexture GXRenderToTexture_98;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x174)] public uint Unk_174;
    [FieldOffset(0x204)] public uint Unk_204;
    [FieldOffset(0x228)] public ulong Unk_228;
    [FieldOffset(0x260)] public ulong Unk_260;
}
