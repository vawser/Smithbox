using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrBoneMoveModule. Bones moved by code instead of the animation</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x37EE690, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What entry 0 follows: 0 is nothing, 2 another character, 3 the rider or the mount.</summary>
    [FieldOffset(0x10)]
    [Source("78C150 stores 3 for a time act event; update 78B600 goes by it: 2 looks a character up (AF80D0), 3 asks RideModule")]
    public int BoneMoveKind0;

    /// <summary>Not named yet. Seen: compared with the result of 6056C81; passed as r9 to 1DA85A0; tested for 0.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to AF80D0.</summary>
    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x24)]
    public ushort Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Entry 0 has to be asked for again in each frame.</summary>
    [FieldOffset(0x2C)]
    [Source("78C150 sets it; 78C2C0 stops entries with it at the next update")]
    public bool IsBoneMoveOneFrame0;

    /// <summary>Not named yet. Seen: returned by 78C040 virtual CS::CSChrBoneMoveModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 78C080 virtual CS::CSChrBoneMoveModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Riding module of the same character.</summary>
    [FieldOffset(0x90)]
    [Source("constructor 78B400 stores it, update 78B600 asks it for the other character")]
    public CSChrRideModule* RideModule;

    /// <summary>One bit for each of the four bone moves that is active.</summary>
    [FieldOffset(0x98)]
    [Source("78C150 sets the bit of an entry it starts, 78C250 clears the bit of one it stops")]
    public uint ActiveEntryMask;

    /// <summary>Bone move in use, 0 to 3.</summary>
    [FieldOffset(0x9C)]
    [Source("78C250 looks the entry up with it and copies its two IDs to A8 and AC")]
    public int CurrentEntryIndex;

    /// <summary>Dummy polygon ID of the current entry.</summary>
    [FieldOffset(0xAC)]
    [Source("78C150 and 78C250 copy it from the entry CurrentEntryIndex names")]
    public int CurrentDummyPolyId;
}
