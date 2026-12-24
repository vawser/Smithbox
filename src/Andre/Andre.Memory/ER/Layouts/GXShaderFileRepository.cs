using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBSI::GXShaderFileRepositoryImpl</summary>
[GameClass("GXBSI::GXShaderFileRepositoryImpl", Vtable = 0x2F0C0A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXShaderFileRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x50)] public ulong Unk_50;
}
