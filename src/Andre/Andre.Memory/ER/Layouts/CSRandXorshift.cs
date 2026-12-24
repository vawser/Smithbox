using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRandXorshift. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRandXorshift", Vtable = 0x29CFE60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRandXorshift
{
    [FieldOffset(0x0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Base;
}
