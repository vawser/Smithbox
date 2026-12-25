using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkBehCharaCreater. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehCharaCreater")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSHkBehCharaCreater
{
    /// <summary>Allocator of the slots</summary>
    [FieldOffset(0x0)]
    [Source("32A5FB0 frees the slots with it")]
    public nint Allocator;

    /// <summary>Places for characters that are being set up</summary>
    [FieldOffset(0x8)]
    [Source("32A5FB0 walks entries of 18h bytes and frees the memory of each")]
    public nint Slots;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x10)]
    [Source("32A5FB0 walks this many entries of +8")]
    public int SlotCapacity;
}
