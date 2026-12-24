using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSOpenChrActivateThresholdRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSOpenChrActivateThresholdRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x252)]
public unsafe struct CSOpenChrActivateThresholdRegionMan
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ushort Unk_18;

    [FieldOffset(0x28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x250)]
    public ushort Unk_250;
}
