using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMapActivateSynchronizer</summary>
[GameClass("CS::CSMapActivateSynchronizer", Vtable = 0x2CA11F0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSMapActivateSynchronizer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
