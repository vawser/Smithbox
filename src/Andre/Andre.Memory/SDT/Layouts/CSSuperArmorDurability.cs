using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSSuperArmorDurability. Super armor that hits wear down until the character flinches</summary>
[GameClass("NS_SPRJ::CSSuperArmorDurability", Vtable = 0x2A8D4F0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSSuperArmorDurability
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character it belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("BDB470 asks it for the action flags")]
    public ChrIns* Owner;

    /// <summary>Super armor left; the character flinches when it is used up.</summary>
    [FieldOffset(0x10)]
    [Source("hits lower it (BDB470); HKS act 3009 ResetSA fills it (BDB660)")]
    public float SuperArmor;

    /// <summary>Maximum super armor in the update before.</summary>
    [FieldOffset(0x14)]
    [Source("BDB690 stores the maximum at the end of each update; when the maximum has changed since, it starts RecoverTimer")]
    public float LastMaxSuperArmor;

    /// <summary>Extra super armor of the animation.</summary>
    [FieldOffset(0x18)]
    [Source("the time act event B56A80 sets it to a part of the full super armor; BDB470 uses it up after SuperArmor")]
    public float AnimSuperArmor;

    /// <summary>Seconds until the super armor is full again.</summary>
    [FieldOffset(0x1C)]
    [Source("BDB470 starts it; the super armor is full again when it runs out")]
    public float RecoverTimer;

    /// <summary>Super armor is used up.</summary>
    [FieldOffset(0x20)]
    [Source("BDB470 sets it when hits use the super armor up")]
    public bool IsBroken;

    /// <summary>IsBroken of the update before.</summary>
    [FieldOffset(0x21)]
    [Source("the update copies IsBroken into it")]
    public bool WasBroken;

    /// <summary>Added to the maximum super armor.</summary>
    [FieldOffset(0x24)]
    [Source("BDB690 adds it to the maximum")]
    public float MaxSuperArmorBonus;
}
