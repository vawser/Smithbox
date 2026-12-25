using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrMissileLockModule. Missile locks of characters other than the local player, whose locks are in LockTgtMan</summary>
[GameClass("CS::CSChrMissileLockModule", Vtable = 0x3825BF0, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct CSChrMissileLockModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Handle of the character being locked; -1 is none.</summary>
    [FieldOffset(0x10)]
    [Source("update 8EE210 gets it from the AI's target, clears all slots when it changes and stores it; the constructor sets it to -1")]
    public ulong TargetHandle;

    /// <summary>Lock of the first of the 32 weapon slots.</summary>
    [FieldOffset(0x18)]
    [Source("8EE210 and 8EDFC0 go through 32 entries of 10 bytes")]
    public CSMissileLockSlot FirstSlot;

    /// <summary>Not named yet. Seen: returned by 8EDEF0 virtual CS::CSChrMissileLockModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
