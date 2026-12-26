using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4DebugFileManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4DebugFileManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4DebugFileManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as r8 to 19DE730.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
