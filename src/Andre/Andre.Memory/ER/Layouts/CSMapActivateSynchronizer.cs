using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapActivateSynchronizer</summary>
[GameClass("CS::CSMapActivateSynchronizer", Vtable = 0x2B9BC68, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMapActivateSynchronizer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
