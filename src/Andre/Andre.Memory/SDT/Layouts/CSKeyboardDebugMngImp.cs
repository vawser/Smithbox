using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSKeyboardDebugMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSKeyboardDebugMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct CSKeyboardDebugMngImp
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0x5)]
    public byte Unk_5;

    [FieldOffset(0x6)]
    public byte Unk_6;

    [FieldOffset(0x7)]
    public byte Unk_7;

    [FieldOffset(0x8)]
    public byte Unk_8;
}
