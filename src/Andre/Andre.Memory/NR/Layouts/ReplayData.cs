using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayData</summary>
[GameClass("CS::ReplayData", Vtable = 0x2C34BA0, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct ReplayData
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    [FieldOffset(0x3F)]
    public ulong Unk_3F;

    /// <summary>Not named yet. Seen: compared with argument rdx; tested for 0; set to 0.</summary>
    [FieldOffset(0x208)]
    public uint Unk_208;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to F61390; used in add with a calculation with argument rdx.</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    /// <summary>Not named yet. Seen: compared with argument rdx; tested for 0; set to 0.</summary>
    [FieldOffset(0x250)]
    public uint Unk_250;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to F61390; used in add with a calculation with argument rdx.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;
}
