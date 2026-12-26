using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventPartsDamageCtrl. Damageable body parts that events made with EMEVD 2004[22].</summary>
[GameClass("NS_SPRJ::SprjEventPartsDamageCtrl", Vtable = 0x2992360, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct SprjEventPartsDamageCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointers to the part damage objects, 0 for free entries.</summary>
    [FieldOffset(0x8)]
    [Source("6DBC70 fills a free entry")]
    public fixed long PartDamages[40];

    /// <summary>Entries in use.</summary>
    [FieldOffset(0x148)]
    [Source("6DBC70 adds 1, 6DBEC0 takes 1 away")]
    public int PartDamageCount;

    /// <summary>Part damage objects made so far.</summary>
    [FieldOffset(0x14C)]
    [Source("6DBC70 adds 1 and spreads the updates over 30 frames by it")]
    public int CreatedCount;
}
