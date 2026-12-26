using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkTaskGraph. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkTaskGraph", Vtable = 0x2A062C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x204)]
public unsafe struct hkTaskGraph
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: sub 1; set to 0.</summary>
    [FieldOffset(0x200)]
    public uint Unk_200;
}
