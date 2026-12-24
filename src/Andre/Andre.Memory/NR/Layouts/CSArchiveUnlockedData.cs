using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSArchiveUnlockedData</summary>
[GameClass("CS::CSArchiveUnlockedData", Vtable = 0x2BE4180, Size = 0x9A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9A0)]
public unsafe struct CSArchiveUnlockedData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    [FieldOffset(0x988)]
    public ulong Unk_988;
}
