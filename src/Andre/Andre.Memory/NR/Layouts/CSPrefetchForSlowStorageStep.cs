using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPrefetchForSlowStorageStep</summary>
[GameClass("CS::CSPrefetchForSlowStorageStep", Vtable = 0x2CCC630, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSPrefetchForSlowStorageStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSPrefetchForSlowStorageStep Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 10B370.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
