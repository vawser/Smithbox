using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiWorld</summary>
[GameClass("NS_SPRJ::SprjHkAiWorld", Vtable = 0x2B6FCC8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct SprjHkAiWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public uint Unk_90;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint DLPlainLightMutex;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0xCB)]
    public byte Unk_CB;

    [FieldOffset(0xCC)]
    public byte Unk_CC;

    [FieldOffset(0xD0)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0xF8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_F8;

    [FieldOffset(0x120)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x148)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_148;

    [FieldOffset(0x170)]
    public byte Unk_170;
}
