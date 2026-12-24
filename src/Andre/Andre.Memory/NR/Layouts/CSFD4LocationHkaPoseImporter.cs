using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationHkaPoseImporter</summary>
[GameClass("CS::CSFD4LocationHkaPoseImporter", Vtable = 0x2C90838, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSFD4LocationHkaPoseImporter
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public ulong Unk_98;
}
