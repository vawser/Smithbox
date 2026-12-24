using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x60. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14EE8)]
public unsafe struct CSNetMan_60
{
    [FieldOffset(0x1454C)] public uint Unk_1454C;
    [FieldOffset(0x14880)] public ulong Unk_14880;
    [FieldOffset(0x14EE0)] public ulong Unk_14EE0;
}
