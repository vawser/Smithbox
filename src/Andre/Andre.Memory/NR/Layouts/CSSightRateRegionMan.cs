using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSightRateRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSightRateRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSSightRateRegionMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
