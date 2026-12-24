using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletIns</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x2A2AED0, Size = 0xE30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE30)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public Vector4 Unk_10;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x30)] public Vector4 Unk_30;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public uint Unk_5C;
    [FieldOffset(0x60)] public FXHGSfxCtrl FXHGSfxCtrl;
    [FieldOffset(0x480)] public ulong Unk_480;
    [FieldOffset(0x498)] public ulong Unk_498;
    [FieldOffset(0x4A0)] public uint Unk_4A0;
    [FieldOffset(0x4A4)] public uint Unk_4A4;
    [FieldOffset(0x4B4)] public uint Unk_4B4;
    [FieldOffset(0x4C0)] public ulong Unk_4C0;
    [FieldOffset(0xA70)] public byte Unk_A70;
    [FieldOffset(0xA74)] public float Unk_A74;
    [FieldOffset(0xA78)] public float Unk_A78;
    [FieldOffset(0xAC0)] public uint Unk_AC0;
    [FieldOffset(0xAE8)] public ulong Unk_AE8;
    [FieldOffset(0xB14)] public float Unk_B14;
    [FieldOffset(0xB18)] public float Unk_B18;
    [FieldOffset(0xB24)] public ulong Unk_B24;

    /// <summary>vtable of an embedded CS::CSTargetingSystemOwner, whose own fields aren't traced</summary>
    [FieldOffset(0xB30)] public nint TargetingSystemOwner;
    [FieldOffset(0xB60)] public CSTargetingSystemBase TargetingSystemBase;
    [FieldOffset(0xD80)] public byte Unk_D80;
    [FieldOffset(0xD81)] public byte Unk_D81;
    [FieldOffset(0xD83)] public ushort Unk_D83;
    [FieldOffset(0xD90)] public CSBulletState BulletState;
    [FieldOffset(0xDC0)] public CSBulletState BulletState_DC0;
    [FieldOffset(0xDF0)] public CSBulletState BulletState_DF0;
    [FieldOffset(0xE18)] public CSBulletIns* Unk_E18;
    [FieldOffset(0xE28)] public ulong Unk_E28;
}
