using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>fslibrmi::RMIMethodRunner. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("fslibrmi::RMIMethodRunner")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10C)]
public unsafe struct RMIMethodRunner
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0; compared with 1; dec.</summary>
    [FieldOffset(0x108)]
    public uint Unk_108;
}
