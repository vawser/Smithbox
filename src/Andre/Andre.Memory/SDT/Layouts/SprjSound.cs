using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSoundImp</summary>
[GameClass("NS_SPRJ::SprjSoundImp", Vtable = 0x2BAB790, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct SprjSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint DLPlainLightMutex;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x81)]
    public byte Unk_81;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xB0)]
    public SprjFD4MoDebugInfo* MoDebugInfo;

    [FieldOffset(0xB8)]
    public SprjFD4DbgSoundIdViewer* DbgSoundIdViewer;

    [FieldOffset(0xC0)]
    public CSFD4DbgSoundPlayer* CSFD4DbgSoundPlayer;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
