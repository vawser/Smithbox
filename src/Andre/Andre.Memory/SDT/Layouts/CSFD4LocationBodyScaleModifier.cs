using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4LocationBodyScaleModifier. Scales the bones of a character with the body proportions of the face settings</summary>
[GameClass("NS_SPRJ::CSFD4LocationBodyScaleModifier", Vtable = 0x2B4F6F0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSFD4LocationBodyScaleModifier
{
    [FieldOffset(0x0)]
    public SprjFD4LocationModifier Base;

    /// <summary>Object that says which proportion each bone follows</summary>
    [FieldOffset(0x68)]
    [Source("F2D920 reads four bytes for each bone through its offset 48h: which proportion, and how much")]
    public nint BoneScaleSource;

    /// <summary>
    /// Body proportions of the character<br/>
    /// Points to a NS_SPRJ::ChrBodyScale<br/>
    /// </summary>
    [FieldOffset(0x70)]
    [Source("F2D7D0 stores its argument; F2D920 reads the seven proportions at 8")]
    public nint BodyScale;

    /// <summary>Translation of bone indexes between two models; null for none</summary>
    [FieldOffset(0x78)]
    [Source("inferred: F2D920 has a bone index translated through it (F60050) if it is set")]
    public MdlObjIdxTrans* BoneIndexMap;
}
