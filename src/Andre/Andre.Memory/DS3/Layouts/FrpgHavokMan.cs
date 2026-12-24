using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgHavokManImp</summary>
[GameClass("NS_SPRJ::FrpgHavokManImp", Vtable = 0x28329D8, Size = 0x228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct FrpgHavokMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSHavokBufferCapacity* HavokBufferCapacity;

    [FieldOffset(0x28)]
    public CSHkThreadLocalProcess* HkThreadLocalProcess;

    [FieldOffset(0x38)]
    public FrpgPhysWorld* PhysWorld;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xED)]
    public byte Unk_ED;

    [FieldOffset(0xF0)]
    public float Unk_F0;

    [FieldOffset(0xF8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x120)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_120;

    [FieldOffset(0x148)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_148;

    [FieldOffset(0x170)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_170;

    [FieldOffset(0x198)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_198;

    [FieldOffset(0x1C0)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_1C0;

    [FieldOffset(0x1E8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_1E8;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x219)]
    public byte Unk_219;

    [FieldOffset(0x21C)]
    public uint Unk_21C;

    [FieldOffset(0x220)]
    public byte Unk_220;

    [FieldOffset(0x221)]
    public byte Unk_221;
}
