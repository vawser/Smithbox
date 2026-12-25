using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayData</summary>
[GameClass("CS::ReplayData", Vtable = 0x2A8D740, Size = 0x238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct ReplayData
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Not named yet. Seen: compared with argument rdx; tested for 0; set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to E1D770; used in add with a calculation with argument rdx.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x224)]
    public uint Unk_224;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to E1D770; tested for 0.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;
}
