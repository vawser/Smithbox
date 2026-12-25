using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSModelIns</summary>
[GameClass("CS::CSModelIns", Vtable = 0x2B38120, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: calls its virtual 48.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rdx to B735A0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to B74F00; passed as rcx to B74E30; add 60h.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>vtable of an embedded CS::CSFD4ModelDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint CSFD4ModelDrawParam;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSModelIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint EzUpdateTask_CSEzRabbitTask_CSModelIns;

    /// <summary>Not named yet. Seen: set to the result of C4BF70; compared with 0; returned by 9F5DF0 virtual CS::CSPartsModelIns[30].</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x141)]
    public byte Unk_141;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x142)]
    public byte Unk_142;
}
