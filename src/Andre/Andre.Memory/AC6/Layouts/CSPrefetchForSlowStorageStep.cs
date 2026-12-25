using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPrefetchForSlowStorageStep</summary>
[GameClass("CS::CSPrefetchForSlowStorageStep", Vtable = 0x3B52A08, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSPrefetchForSlowStorageStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSPrefetchForSlowStorageStep Base;
}
