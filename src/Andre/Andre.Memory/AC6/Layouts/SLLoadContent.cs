using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLLoadContent</summary>
[GameClass("SaveLoad2::SLLoadContent", Vtable = 0x4199E28, Size = 0x290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct SLLoadContent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SLContentFormat SLContentFormat;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt64); points to a table of 1-byte steps (UInt32); is an index into a table.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28C)]
    public uint Unk_28C;
}
