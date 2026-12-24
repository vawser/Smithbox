using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiAreaCustomObserve. One area an AI script watches.</summary>
[GameClass("CS::CSAiAreaCustomObserve", Vtable = 0x2A03C88, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSAiAreaCustomObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number the script gave the area.</summary>
    [FieldOffset(0x8)]
    [Source("2B8FA0 searches it; AI Lua GetAreaObserveSlot returns it")]
    public byte Slot;

    /// <summary>A target is in the area.</summary>
    [FieldOffset(0x10)]
    [Source("2BAB10 stores the result of the check")]
    public bool IsInside;

    /// <summary>A target was in the area in the last frame.</summary>
    [FieldOffset(0x11)]
    [Source("2BAB10 copies IsInside before the check")]
    public bool WasInside;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
