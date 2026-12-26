using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrInsProxyListener. Its size isn't known: the struct ends at the last field found. Remembers which characters and objects the collision capsule of a character touches</summary>
[GameClass("NS_SPRJ::ChrInsProxyListener", Vtable = 0x2A03630)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrInsProxyListener
{
    [FieldOffset(0x0)]
    public hknpCharacterProxyListener Base;

    /// <summary>Character the capsule belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 931800 stores its argument, the m_owner of the physics module (BC2610)")]
    public ChrIns* Owner;

    /// <summary>First node of the list of touched objects: the object and the next node.</summary>
    [FieldOffset(0x20)]
    [Source("931B80 stores the new node here when the list is empty; BC4390 uses the list")]
    public nint FirstTouched;

    /// <summary>Last node of the list of touched objects.</summary>
    [FieldOffset(0x28)]
    [Source("931B80 hangs the new node behind it")]
    public nint LastTouched;
}
