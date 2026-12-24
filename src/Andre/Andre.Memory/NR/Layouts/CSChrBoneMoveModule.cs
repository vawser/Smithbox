using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBoneMoveModule. Bones moved by code instead of the animation</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x2C10860, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public byte Unk_78;

    /// <summary>Riding module of the same character.</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor")]
    public CSChrRideModule* RideModule;

    /// <summary>One bit for each of the four bone moves that is active.</summary>
    [FieldOffset(0x1D8)]
    [Source("function 420750 clears the bit of an entry it stops")]
    public uint ActiveEntryMask;

    /// <summary>Bone move in use, 0 to 3.</summary>
    [FieldOffset(0x1E0)]
    [Source("the constructor and 420750 copy two values of that entry")]
    public int CurrentEntryIndex;
}
