using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDlcImp</summary>
[GameClass("CS::CSDlcImp", Vtable = 0x2CC3D10, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSDlcPlatformImp_forSteam* DlcPlatformImp_forSteam;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x42)] public byte Unk_42;
    [FieldOffset(0x43)] public byte Unk_43;
    [FieldOffset(0x44)] public byte Unk_44;
    [FieldOffset(0x45)] public byte Unk_45;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
}
