using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLuaEventObserver</summary>
[GameClass("CS::CSLuaEventObserver", Vtable = 0x2A653B8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSLuaEventObserver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 58FBE0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 591D90; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 590190.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 591DF0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
