using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4ParameterManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParameterManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FD4ParameterManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of FD4ParameterManager.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
