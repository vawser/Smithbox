using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHavokManImp</summary>
[GameClass("CS::CSHavokManImp", Vtable = 0x2B955D8, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public CSHkThreadLocalProcess* HkThreadLocalProcess;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x42)] public byte Unk_42;
    [FieldOffset(0x48)] public ulong Unk_48;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)] public nint DLPlainAdaptiveMutex_1;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public CSHavokBufferCapacity* HavokBufferCapacity;
    [FieldOffset(0x98)] public CSPhysWorld* PhysWorld;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0xE4)] public uint Unk_E4;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public uint Unk_F8;
    [FieldOffset(0xFC)] public uint Unk_FC;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public uint Unk_108;
    [FieldOffset(0x10C)] public uint Unk_10C;
    [FieldOffset(0x110)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x138)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_138;
    [FieldOffset(0x160)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_160;
    [FieldOffset(0x188)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_188;
    [FieldOffset(0x1B0)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1B0;
    [FieldOffset(0x1D8)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D8;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x208)] public float Unk_208;
    [FieldOffset(0x20C)] public float Unk_20C;
    [FieldOffset(0x210)] public byte Unk_210;
    [FieldOffset(0x213)] public byte Unk_213;
}
