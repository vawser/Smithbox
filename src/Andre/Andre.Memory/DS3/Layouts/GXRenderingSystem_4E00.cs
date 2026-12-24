using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x4E00. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+4E00")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x530)]
public unsafe struct GXRenderingSystem_4E00
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public DLLifecycleAdapter_DLPlainSpinLock DLLifecycleAdapter_DLPlainSpinLock;
}
