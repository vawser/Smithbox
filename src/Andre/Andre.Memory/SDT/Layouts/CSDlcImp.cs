using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDlcImp</summary>
[GameClass("NS_SPRJ::CSDlcImp", Vtable = 0x2BB4EE0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSDlcPlatformImp_forSteam* DlcPlatformImp_forSteam;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x44)]
    public ushort Unk_44;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
