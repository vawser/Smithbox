using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLMOW::MOEmitterObject</summary>
[GameClass("DLMOW::MOEmitterObject", Vtable = 0x3148338, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct MOEmitterObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wwise ID made from the name, -1 = none</summary>
    [FieldOffset(0x20)]
    [Source("2212460 clears it to -1; the ID is made from the name")]
    public ulong NameId;

    /// <summary>Not named yet. Seen: passed as rdx to 2233560; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
