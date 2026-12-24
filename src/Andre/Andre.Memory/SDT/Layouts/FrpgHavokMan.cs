using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgHavokManImp</summary>
[GameClass("NS_SPRJ::FrpgHavokManImp", Vtable = 0x2A062B0, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct FrpgHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public CSHkThreadLocalProcess* HkThreadLocalProcess;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public CSHavokBufferCapacity* HavokBufferCapacity;

    [FieldOffset(0x98)]
    public FrpgPhysWorld* PhysWorld;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public uint Unk_108;

    [FieldOffset(0x10C)]
    public uint Unk_10C;

    [FieldOffset(0x110)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x138)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_138;

    [FieldOffset(0x160)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_160;

    [FieldOffset(0x188)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_188;

    [FieldOffset(0x1B0)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_1B0;

    [FieldOffset(0x1D8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_1D8;

    [FieldOffset(0x200)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_200;

    [FieldOffset(0x228)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_228;

    [FieldOffset(0x250)]
    public float Unk_250;

    [FieldOffset(0x254)]
    public byte Unk_254;

    [FieldOffset(0x256)]
    public byte Unk_256;
}
