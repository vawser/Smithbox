using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXVFX::I::GXVfxEffectorManager</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager", Vtable = 0x3062498, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct GXVfxEffectorManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public GXVfxEffectorManager_18* Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public Vector4 Unk_50;
    [FieldOffset(0x60)] public Vector4 Unk_60;
    [FieldOffset(0x70)] public Vector4 Unk_70;
    [FieldOffset(0x80)] public Vector4 Unk_80;
    [FieldOffset(0x90)] public uint Unk_90;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0xE4)] public uint Unk_E4;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xE8)] public nint DLPlainLightMutex;
    [FieldOffset(0x118)] public byte Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x158)] public ulong Unk_158;
}
