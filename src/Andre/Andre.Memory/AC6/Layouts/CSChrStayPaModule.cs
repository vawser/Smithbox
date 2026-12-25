using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrStayPaModule. Pulse Armor that a bullet puts up at a fixed place and that stays there</summary>
[GameClass("CS::CSChrStayPaModule", Vtable = 0x381C060, Size = 0x390)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x390)]
public unsafe struct CSChrStayPaModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Radius of the shield (stayPa_Radius).</summary>
    [FieldOffset(0x20)]
    [Source("8A6B40 copies the values of the bullet; 8A74F0 passes this one to the effect as its size")]
    public float Radius;

    /// <summary>Highest strength of the shield (stayPa_MaxHp).</summary>
    [FieldOffset(0x24)]
    [Source("8A6B40 fills Hp with it, 8A70E0 keeps Hp at or below it")]
    public float MaxHp;

    /// <summary>Strength the shield gains per second, or loses when it is negative (stayPa_AddHpPerSec).</summary>
    [FieldOffset(0x28)]
    [Source("8A70E0 adds it per second to Hp")]
    public float HpPerSecond;

    /// <summary>Material for the sound of a hit on the shield.</summary>
    [FieldOffset(0x2C)]
    [Source("inferred: 8A6D30 copies it into the hit at 244, beside the material at 30; 8A7180 plays the hit")]
    public ushort DefenseSeMaterial;

    /// <summary>Material for the effect of a hit on the shield.</summary>
    [FieldOffset(0x30)]
    [Source("inferred: 8A6D30 copies it into the hit at 240")]
    public ushort DefenseSfxMaterial;

    /// <summary>Visual effect of the shield appearing (stayPa_LaunchSfxId).</summary>
    [FieldOffset(0x34)]
    [Source("8A6B40 plays it once when the shield appears")]
    public int LaunchSfxId;

    /// <summary>Visual effect that stays while the shield stands (stayPa_LaunchKeepSfxId).</summary>
    [FieldOffset(0x38)]
    [Source("8A6B40 plays it and keeps its handle")]
    public int KeepSfxId;

    /// <summary>Visual effect of the shield being shot down (stayPa_BreakSfxId).</summary>
    [FieldOffset(0x3C)]
    [Source("8A7720 plays it when it ends for reason 0, which a hit gives that brings Hp to 0 (8A6D30)")]
    public int BreakSfxId;

    /// <summary>Visual effect of the shield ending in another way (stayPa_ReleaseSfxId).</summary>
    [FieldOffset(0x40)]
    [Source("8A7720 plays it for the other reasons: time over, owner dead, a new shield")]
    public int ReleaseSfxId;

    /// <summary>The shield stands.</summary>
    [FieldOffset(0x44)]
    [Source("8A6B40 sets it, 8A7720 clears it; 8A70E0 does nothing without it")]
    public bool IsActive;

    /// <summary>The shield's state changed and has to be sent to the other players.</summary>
    [FieldOffset(0x45)]
    [Source("inferred: 8A6D30, 8A70E0 and 8A6B40 set it whenever Hp or IsActive changed; 8A6EB0 writes Hp to a network packet")]
    public bool NeedsSync;

    /// <summary>Strength the shield has left.</summary>
    [FieldOffset(0x48)]
    [Source("8A6D30 takes the damage off, 8A70E0 adds HpPerSecond; at 0 the shield ends")]
    public float Hp;

    /// <summary>Place of the shield in the world.</summary>
    [FieldOffset(0x50)]
    [Source("8A6B40 builds it with the place the bullet gives as its last row; 8A74F0 hands it to the effect")]
    public Matrix4x4 Transform;

    /// <summary>vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint FXHGSfxCtrl;
}
