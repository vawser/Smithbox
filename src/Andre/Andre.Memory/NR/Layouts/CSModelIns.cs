using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSModelIns", Vtable = 0x2C70990)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11B)]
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

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSModelIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD8)]
    public nint EzUpdateTask_CSEzRabbitTask_CSModelIns;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x119)]
    public byte Unk_119;

    [FieldOffset(0x11A)]
    public byte Unk_11A;
}
