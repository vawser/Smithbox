using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PcOptionData</summary>
[GameClass("NS_SPRJ::PcOptionData", Vtable = 0x27C4D58, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct PcOptionData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x17)]
    public byte Unk_17;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x22)]
    public byte Unk_22;

    [FieldOffset(0x23)]
    public byte Unk_23;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x25)]
    public byte Unk_25;

    [FieldOffset(0x26)]
    public byte Unk_26;

    [FieldOffset(0x27)]
    public byte Unk_27;
}
