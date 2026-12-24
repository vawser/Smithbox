using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSModelIns", Vtable = 0x2B38120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x143)]
public unsafe struct CSModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>vtable of an embedded CS::CSFD4ModelDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint CSFD4ModelDrawParam;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSModelIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint EzUpdateTask_CSEzRabbitTask_CSModelIns;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x141)]
    public byte Unk_141;

    [FieldOffset(0x142)]
    public byte Unk_142;
}
