using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletIns</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x2C07680, Size = 0x630)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x630)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)] public FieldInsBase Base;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public uint Unk_5C;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public uint Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0xA4)] public uint Unk_A4;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0x1E8)] public ulong Unk_1E8;
    [FieldOffset(0x218)] public byte Unk_218;
    [FieldOffset(0x21C)] public float Unk_21C;
    [FieldOffset(0x220)] public float Unk_220;
    [FieldOffset(0x270)] public uint Unk_270;
    [FieldOffset(0x2BC)] public byte Unk_2BC;
    [FieldOffset(0x2D4)] public float Unk_2D4;
    [FieldOffset(0x2D8)] public float Unk_2D8;
    [FieldOffset(0x2E4)] public ulong Unk_2E4;

    /// <summary>vtable of an embedded CS::CSTargetingSystemOwner, whose own fields aren't traced</summary>
    [FieldOffset(0x2F0)] public nint TargetingSystemOwner;
    [FieldOffset(0x320)] public CSTargetingSystemBase TargetingSystemBase;
    [FieldOffset(0x580)] public byte Unk_580;
    [FieldOffset(0x581)] public byte Unk_581;
    [FieldOffset(0x583)] public ushort Unk_583;

    /// <summary>vtable of an embedded CS::CSBulletState, whose own fields aren't traced</summary>
    [FieldOffset(0x590)] public nint BulletState;

    /// <summary>vtable of an embedded CS::CSBulletState, whose own fields aren't traced</summary>
    [FieldOffset(0x5C0)] public nint BulletState_5C0;

    /// <summary>vtable of an embedded CS::CSBulletState, whose own fields aren't traced</summary>
    [FieldOffset(0x5F0)] public nint BulletState_5F0;
    [FieldOffset(0x618)] public CSBulletIns* Unk_618;
    [FieldOffset(0x628)] public ulong Unk_628;
}
