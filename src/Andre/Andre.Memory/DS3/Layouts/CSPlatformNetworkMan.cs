using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSPlatformNetworkManImp</summary>
[GameClass("NS_SPRJ::CSPlatformNetworkManImp", Vtable = 0x2977098, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x58)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_58;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public uint Unk_C0;
}
