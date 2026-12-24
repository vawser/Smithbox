using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjWorldObjActManImpl</summary>
[GameClass("NS_SPRJ::SprjWorldObjActManImpl", Vtable = 0x278A810, Size = 0x22E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22E0)]
public unsafe struct SprjWorldObjActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x2290)]
    public ulong Unk_2290;

    [FieldOffset(0x2298)]
    public uint Unk_2298;

    [FieldOffset(0x22A0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x22C0)]
    public byte Unk_22C0;

    [FieldOffset(0x22C8)]
    public ulong Unk_22C8;
}
