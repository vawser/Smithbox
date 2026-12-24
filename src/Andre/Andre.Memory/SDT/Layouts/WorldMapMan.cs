using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldMapManImp</summary>
[GameClass("NS_SPRJ::WorldMapManImp", Vtable = 0x29E4818, Size = 0x2820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2820)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x27D0)]
    public ulong Unk_27D0;

    [FieldOffset(0x27D8)]
    public ulong Unk_27D8;

    [FieldOffset(0x27E0)]
    public ulong Unk_27E0;

    [FieldOffset(0x27E8)]
    public float Unk_27E8;

    [FieldOffset(0x27F0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;
}
