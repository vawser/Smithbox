using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSightRateRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSightRateRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSSightRateRegionMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x30)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x268)] public ulong Unk_268;
}
