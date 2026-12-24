using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLMOW::MOEmitterObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLMOW::MOEmitterObject", Vtable = 0x3148338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct MOEmitterObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x58)]
    public uint Unk_58;
}
