using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4DebugMenuItem</summary>
[GameClass("FD4::FD4DebugMenuItem", Vtable = 0x2945578, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4DebugMenuItem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 2643D30; compared with 0; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;

    /// <summary>Not named yet. Seen: copied to FD4::FD4DebugMenuItem+8+10; returned by 4CFEB0 virtual FD4::FD4DebugMenuItem[10]; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 2); and -6; or a calculation with a calculation with argument rdx.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;
}
