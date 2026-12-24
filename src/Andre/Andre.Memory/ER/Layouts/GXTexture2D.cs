using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTexture2D</summary>
[GameClass("GXBS::GXTexture2D", Vtable = 0x2F0AD28, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTexture2D
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
}
