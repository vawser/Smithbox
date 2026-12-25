using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAddWeaponHoldAnimModule. Animations laid over the current one for the way the weapons are held</summary>
[GameClass("CS::CSAddWeaponHoldAnimModule", Vtable = 0x37EAFE0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSAddWeaponHoldAnimModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>First of up to three added animations that are playing.</summary>
    [FieldOffset(0x10)]
    [Source("update 76CDC0 goes through the entries in steps of 2C")]
    public CSWeaponHoldAnim FirstHoldAnim;

    /// <summary>Not named yet. Seen: returned by 76CC30 virtual CS::CSAddWeaponHoldAnimModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Number of added animations that are playing.</summary>
    [FieldOffset(0x98)]
    [Source("update 76CDC0 goes through as many entries; 76DDD0 refuses a fourth")]
    public ulong HoldAnimCount;

    /// <summary>Animation slots of the model that are free for these animations.</summary>
    [FieldOffset(0xA0)]
    [Source("constructor puts 1E and 1F in; update 76CDC0 takes the last one for a new animation and puts it back when the animation ends")]
    public fixed int FreeAnimSlots[3];

    /// <summary>Number of entries in FreeAnimSlots.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor counts it up for each entry of FreeAnimSlots; update 76CDC0 starts nothing at 0")]
    public ulong FreeAnimSlotCount;

    /// <summary>Which of its weapon stance animations an NPC uses.</summary>
    [FieldOffset(0xB8)]
    [Source("76CC40 copies NpcParam.wepPoseAddAnimDefaultSlot; update 76CDC0 replaces it with WeaponHoldAnimSlot of the action flag module when that isn't below 0")]
    public int NpcAnimSlot;
}
