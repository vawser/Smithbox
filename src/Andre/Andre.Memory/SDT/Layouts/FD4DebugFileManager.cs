using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4DebugFileManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4DebugFileManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4DebugFileManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
