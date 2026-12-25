using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationMtx44ChrEntity. Its size isn't known: the struct ends at the last field found. Place in the world that belongs to a character</summary>
[GameClass("CS::CSFD4LocationMtx44ChrEntity")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSFD4LocationMtx44ChrEntity
{
    /// <summary>Position and rotation in the world.</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 12E3E20 copies the given matrix here, 708960 reads and writes it")]
    public Matrix4x4 Matrix;

    /// <summary>The character; null for none.</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 12E3BE0 stores its argument; the character control's constructor 6FE690 calls it")]
    public ChrIns* Character;
}
