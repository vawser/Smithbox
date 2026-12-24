using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4DebugMenuManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4DebugMenuManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4DebugMenuManager
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
