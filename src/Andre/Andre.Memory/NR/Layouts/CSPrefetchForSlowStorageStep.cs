using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPrefetchForSlowStorageStep</summary>
[GameClass("CS::CSPrefetchForSlowStorageStep", Vtable = 0x2CCC630, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSPrefetchForSlowStorageStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSPrefetchForSlowStorageStep Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
