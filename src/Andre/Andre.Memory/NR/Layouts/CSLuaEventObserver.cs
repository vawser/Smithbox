using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventObserver</summary>
[GameClass("CS::CSLuaEventObserver", Vtable = 0x2C259D8, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSLuaEventObserver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); copied to another object.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
