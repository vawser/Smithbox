using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrResistModule. Build-up of the status effects, in this order in every array: burn, stun, high plasma, curse 1, curse 2 and depleted uranium toxic</summary>
[GameClass("CS::CSChrResistModule", Vtable = 0x3811F78, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrResistModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What is left before the status effect starts.</summary>
    [FieldOffset(0x10)]
    [Source("860550 lowers it by SpEffectParam burnAttackPower, registStun, registHighPlasma, registCurse and registDepletedUraniumToxic; the debug text 861400 prints it before MaxResist")]
    public fixed int Resist[6];

    /// <summary>Full resistance, to which Resist refills.</summary>
    [FieldOffset(0x28)]
    [Source("update 861280 fills it from virtual 7B0 of ChrIns; 861160 keeps Resist at or below it")]
    public fixed int MaxResist[6];

    /// <summary>Recovery not yet added to Resist.</summary>
    [FieldOffset(0x40)]
    [Source("function 861160 keeps the part of the recovery below 1 here")]
    public fixed float RecoverRemainder[6];

    /// <summary>One bit for each status effect that has started.</summary>
    [FieldOffset(0x58)]
    [Source("860550 sets bit 3 and 4 for the two curse levels")]
    public uint TriggeredFlags;

    /// <summary>While MaxResist changes in this update, Resist moves with it.</summary>
    [FieldOffset(0x5C)]
    [Source("inferred: update 861280 skips keeping the lost amount while it is off and clears it at the end")]
    public bool KeepsLostResist;
}
