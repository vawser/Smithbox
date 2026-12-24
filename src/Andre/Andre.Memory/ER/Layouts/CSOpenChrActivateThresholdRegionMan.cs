using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSOpenChrActivateThresholdRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSOpenChrActivateThresholdRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x252)]
public unsafe struct CSOpenChrActivateThresholdRegionMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ushort Unk_18;

    [FieldOffset(0x1A)]
    public ushort Unk_1A;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x250)]
    public ushort Unk_250;
}
