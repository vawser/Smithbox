using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetResonanceMagicDb. Magic that grows stronger when many players use it; a leftover</summary>
[GameClass("NS_SPRJ::FrpgNetResonanceMagicDb", Vtable = 0x29C0970, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct FrpgNetResonanceMagicDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 786D10 inserts into")]
    public nint MagicsAllocator;

    /// <summary>List of the resonance magics known here (FrpgNetResonanceMagicDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("786D10 inserts each one once, update 786800 drops expired ones")]
    public nint MagicsHead;

    [FieldOffset(0x30)]
    [Source("update 786800 lowers it")]
    public long MagicCount;

    [FieldOffset(0x38)]
    [Source("786D10 compares the list with it, constructor 7864B0 sets 16")]
    public int MaxMagics;

    /// <summary>Magics that are active in the world now.</summary>
    [FieldOffset(0x3C)]
    [Source("update 786800 takes it from the magic manager at 50")]
    public int ActiveMagicCount;

    /// <summary>Number of active magics that gives full strength.</summary>
    [FieldOffset(0x40)]
    [Source("update 786800 divides the active count by it, constructor 7864B0 sets 10")]
    public int FullStrengthCount;

    /// <summary>1 for full strength.</summary>
    [FieldOffset(0x44)]
    [Source("update 786800: active count divided by FullStrengthCount")]
    public float Strength;

    /// <summary>Step of the strength, 0 to 4.</summary>
    [FieldOffset(0x48)]
    [Source("update 786800 sets it by steps of the strength: 4 from 1, 3 from 0.5, 2 from 0.2, 786A00 gives it to the magic slot")]
    public int StrengthLevel;

    /// <summary>
    /// The magics placed in the world.<br/>
    /// Points to a NS_SPRJ::ResonanceMagicInsMan<br/>
    /// </summary>
    [FieldOffset(0x50)]
    [Source("7866A0 creates it, 786730 frees it, 786B40 adds a magic to it")]
    public nint MagicInsMan;

    /// <summary>Fixed step of the strength, -1 to use StrengthLevel.</summary>
    [FieldOffset(0x58)]
    [Source("constructor 7864B0 sets -1, 786A00 gives it to the magic slot instead of StrengthLevel unless it is negative")]
    public int StrengthLevelOverride;
}
