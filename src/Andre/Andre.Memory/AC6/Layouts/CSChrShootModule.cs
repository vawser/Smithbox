using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrShootModule. Starts and keeps up the shooting of all weapon slots</summary>
[GameClass("CS::CSChrShootModule", Vtable = 0x3826040, Size = 0xCC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC0)]
public unsafe struct CSChrShootModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>One bit for each weapon slot that starts to shoot in this update.</summary>
    [FieldOffset(0x10)]
    [Source("update 8EF590 sets the bit of a slot that starts to shoot")]
    public uint StartedSlots;

    /// <summary>One bit for each weapon slot that is shooting.</summary>
    [FieldOffset(0x14)]
    [Source("update 8EF590 sets the bit of a slot when it starts and clears it when it ends")]
    public uint ShootingSlots;

    /// <summary>One bit for each weapon slot that fires a shot in this update.</summary>
    [FieldOffset(0x18)]
    [Source("update 8EF590 sets the bit of a slot that fires; 8EFD80 fires each of them with 8F0DE0 and clears it")]
    public uint FiringSlots;

    /// <summary>Not named yet. Seen: compared with 0; or.</summary>
    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Shots the animation asked for, for each weapon slot.</summary>
    [FieldOffset(0x30)]
    [Source("8EF4E0 adds 1, called by the behaviour function 7CBE40; 8EF590 doesn't fire a held shot while it is above 0")]
    public fixed int AnimShotRequests[32];

    /// <summary>Shots each weapon slot has fired.</summary>
    [FieldOffset(0xB0)]
    [Source("8EFD80 adds 1 for each shot and goes back to 0 above 999,999,999")]
    public fixed int ShotCounts[32];

    /// <summary>At least one slot has an aim worked out ahead.</summary>
    [FieldOffset(0x130)]
    [Source("update 8EF590 sets it when it has worked out the aim of a slot in SharedAimSlots, else clears it")]
    public bool HasSharedAim;

    /// <summary>One bit for each weapon slot whose aim is worked out ahead of the shot.</summary>
    [FieldOffset(0x134)]
    [Source("update 8EF590 sets the bit of a slot from the action flag module and clears all of them at the end")]
    public uint SharedAimSlots;

    /// <summary>Aim of the first of the 32 weapon slots, worked out ahead of the shot.</summary>
    [FieldOffset(0x140)]
    [Source("vtable of an embedded CS::CSChrShootModule+140, whose own fields aren't traced")]
    public nint FirstSharedAim;

    /// <summary>Shooting state of the first of the 32 weapon slots.</summary>
    [FieldOffset(0x940)]
    [Source("update 8EF590 goes through 32 entries of 10 bytes")]
    public CSShootSlotState FirstSlotState;

    /// <summary>Behaviour each shooting slot uses instead of the weapon's own; -1 is none.</summary>
    [FieldOffset(0xB40)]
    [Source("8EF590 copies them from the slot states; 8F0DE0 looks the behaviour of the shot up with it")]
    public fixed int BehaviorJudgeIds[32];

    /// <summary>Shooting direction type for each shooting slot; -1 takes the weapon's own.</summary>
    [FieldOffset(0xBC0)]
    [Source("8EF590 copies them from the slot states and uses AttackActionParam.bulletShootDirType for -1")]
    public fixed int ShootDirTypes[32];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xC40)]
    public ulong Unk_C40;

    /// <summary>Not named yet. Seen: copied to CS::CSChrShootModule+C50; set to the result of 8F1920; compared with CS::CSChrShootModule+C50.</summary>
    [FieldOffset(0xC48)]
    public ulong Unk_C48;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt32); is an index into a table; returned by 8EEDD0.</summary>
    [FieldOffset(0xC50)]
    public ulong Unk_C50;

    /// <summary>Not named yet. Seen: compared with CS::CSChrShootModule+C50; sub CS::CSChrShootModule+C50; sub CS::CSChrShootModule+C48.</summary>
    [FieldOffset(0xC58)]
    public ulong Unk_C58;

    /// <summary>Allocator of the list of delayed cartridges.</summary>
    [FieldOffset(0xC60)]
    [Source("constructor stores the allocator in front of the three pointers of the list")]
    public nint DelayedCartridgesAllocator;

    /// <summary>First of the cartridges that are still to be thrown out.</summary>
    [FieldOffset(0xC68)]
    [Source("8EFD80 goes through the list in steps of 14")]
    public CSDelayedCartridge* DelayedCartridgesBegin;

    /// <summary>End of the list of delayed cartridges.</summary>
    [FieldOffset(0xC70)]
    [Source("8EFD80 stops there and moves it back by 14 when it removes one")]
    public nint DelayedCartridgesEnd;

    /// <summary>End of the memory of the list of delayed cartridges.</summary>
    [FieldOffset(0xC78)]
    [Source("inferred: last pointer of the list at C60")]
    public nint DelayedCartridgesCapacity;

    /// <summary>Not named yet. Seen: copied to CS::CSChrShootModule+C88; address passed as r8 to 835A20; address passed as r9 to 8EFF60.</summary>
    [FieldOffset(0xC80)]
    public ulong Unk_C80;

    /// <summary>Not named yet. Seen: set to CS::CSChrShootModule+C80; set to -1.</summary>
    [FieldOffset(0xC88)]
    public ulong Unk_C88;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC90)]
    public byte Unk_C90;

    /// <summary>The animation asked a weapon slot for a shot since the last update.</summary>
    [FieldOffset(0xC91)]
    [Source("8EF4E0 sets it for each weapon slot; update 8EF590 uses it up and clears it")]
    public fixed bool HasAnimShotRequest[32];
}
