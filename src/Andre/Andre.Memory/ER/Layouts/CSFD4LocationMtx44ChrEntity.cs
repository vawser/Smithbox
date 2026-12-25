using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationMtx44ChrEntity. Place in the world that belongs to a character</summary>
[GameClass("CS::CSFD4LocationMtx44ChrEntity", Vtable = 0x2B70D48, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFD4LocationMtx44ChrEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationMtx44Entity Base;

    /// <summary>The character; null for none.</summary>
    [FieldOffset(0xB0)]
    [Source("B43FC0 passes it to 3F8660, a function of ChrIns")]
    public ChrIns* Character;
}
