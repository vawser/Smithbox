using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjHkAiWorld</summary>
[GameClass("NS_SPRJ::SprjHkAiWorld", Vtable = 0x29626D8, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct SprjHkAiWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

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

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public uint Unk_90;

    /// <summary>Points to a NS_SPRJ::SprjHkAiPathFindingInfo</summary>
    [FieldOffset(0x98)]
    public nint HkAiPathFindingInfo;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA8)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xE0)]
    public byte Unk_E0;

    [FieldOffset(0xE2)]
    public byte Unk_E2;

    [FieldOffset(0xE8)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x110)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_110;
}
