using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSDlcImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDlcImp", Vtable = 0x299ED68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x46)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x43)]
    public byte Unk_43;

    [FieldOffset(0x45)]
    public byte Unk_45;
}
