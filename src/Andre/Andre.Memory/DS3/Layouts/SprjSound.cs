using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjSoundImp</summary>
[GameClass("NS_SPRJ::SprjSoundImp", Vtable = 0x2997368, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct SprjSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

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

    [FieldOffset(0x50)]
    public SprjSound_50* Unk_50;

    [FieldOffset(0x58)]
    public SprjSound_58* Unk_58;

    [FieldOffset(0x60)]
    public SprjSound_60* Unk_60;
}
