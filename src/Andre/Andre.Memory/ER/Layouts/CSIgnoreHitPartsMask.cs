using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSIgnoreHitPartsMask</summary>
[GameClass("CS::CSIgnoreHitPartsMask", Vtable = 0x2A3ED30, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct CSIgnoreHitPartsMask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
