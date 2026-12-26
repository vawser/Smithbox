using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FdpChrCeremonyModule. Carrying a body to a ceremony, a leftover with its own debug menu</summary>
[GameClass("NS_SPRJ::FdpChrCeremonyModule", Vtable = 0x2A7BB50, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct FdpChrCeremonyModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>A ceremony can be held on this character.</summary>
    [FieldOffset(0x10)]
    [Source("debug text \"儀式を受けれるか\" (B5DFF0); B5E5F0 sets it")]
    public bool CanReceiveCeremony;

    /// <summary>The character starts a ceremony.</summary>
    [FieldOffset(0x11)]
    [Source("debug text \"儀式を行うか\" (B5DFF0); B5FB90 sets it")]
    public bool DoesCeremony;

    /// <summary>The ceremony has been held.</summary>
    [FieldOffset(0x15)]
    [Source("debug text \"儀式実行済み\" (B5DFF0)")]
    public bool IsCeremonyDone;

    /// <summary>Step of the ceremony.</summary>
    [FieldOffset(0x20)]
    [Source("debug text \"ステート\" (B5DFF0)")]
    public int State;

    /// <summary>Debug: the head of a carried body is held, too.</summary>
    [FieldOffset(0x74)]
    [Source("debug text \"死体運び時頭のアタッチ\" (B5DFF0)")]
    public bool AttachesHead;

    /// <summary>The character carries a body.</summary>
    [FieldOffset(0x75)]
    [Source("debug text \"運び中\" (B5DFF0)")]
    public bool IsCarrying;

    /// <summary>The body is being carried.</summary>
    [FieldOffset(0x76)]
    [Source("debug text \"運ばれ中\" (B5DFF0)")]
    public bool IsCarried;

    /// <summary>The body follows its animation and not the physics.</summary>
    [FieldOffset(0x77)]
    [Source("debug text \"死体キーフレーム化\" (B5DFF0)")]
    public bool IsCorpseKeyframed;

    /// <summary>A ceremony is going on.</summary>
    [FieldOffset(0x78)]
    [Source("debug text \"儀式中\" (B5DFF0)")]
    public bool IsInCeremony;

    /// <summary>Not named yet. Seen: address passed as r8 to 25E1AA0; set to 1.</summary>
    [FieldOffset(0x7A)]
    public byte Unk_7A;

    /// <summary>Debug: item ID of the ceremony sword to equip.</summary>
    [FieldOffset(0x7C)]
    [Source("debug text \"装備する儀式剣の道具ID\" (B5DFF0)")]
    public int CeremonySwordId;
}
