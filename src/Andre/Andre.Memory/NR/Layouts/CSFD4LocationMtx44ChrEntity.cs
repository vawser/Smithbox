using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMtx44ChrEntity</summary>
[GameClass("CS::CSFD4LocationMtx44ChrEntity", Vtable = 0x2C8FA00, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFD4LocationMtx44ChrEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationMtx44Entity Base;

    /// <summary>The character; null for none.</summary>
    [FieldOffset(0xB0)]
    [Source("C80D10 passes it to 3D87A0, a function of ChrIns, and builds the matrix from the answer")]
    public ChrIns* Character;
}
