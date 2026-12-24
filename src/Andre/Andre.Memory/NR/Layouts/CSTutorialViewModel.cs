using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTutorialViewModel</summary>
[GameClass("CS::CSTutorialViewModel", Vtable = 0x2C49E80, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSTutorialViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x15)]
    public byte Unk_15;

    [FieldOffset(0x16)]
    public byte Unk_16;
}
