using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBoneMoveModule. Bones moved by code instead of the animation</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x2C10860, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What entry 0 follows: 0 nothing, 1 an entity, 2 another character, 3 the rider or the mount.</summary>
    [FieldOffset(0x10)]
    [Source("function 4205C0 stores 1 for an event (4206D0) and 3 for a time act event (420710); update 41F750 goes three ways by it")]
    public int BoneMoveKind0;

    /// <summary>Not named yet. Seen: address passed as rdx to 399190; passed as rdx to 399190.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 10h.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Bone that entry 0 moves; -1 while it isn't known.</summary>
    [FieldOffset(0x68)]
    [Source("function 4205C0 looks the name of the bone up, or 41F6C0 once the model is there; 41F750 skips the entry while it is negative")]
    public int BoneIndex0;

    /// <summary>Entity ID that entry 0 follows.</summary>
    [FieldOffset(0x70)]
    [Source("update 41F750 looks the entity up with it for kinds 1 and 2 and skips the entry when it is 0")]
    public int BoneMoveEntityId0;

    /// <summary>Dummy polygon the bone of entry 0 is put on.</summary>
    [FieldOffset(0x74)]
    [Source("inferred: update 41F750 asks the entity or partner for one position and rotation with it; 4206D0 gives 150")]
    public int BoneMoveDummyPolyId0;

    /// <summary>Entry 0 has to be asked for again in each frame.</summary>
    [FieldOffset(0x78)]
    [Source("420710 sets it and 4206D0 clears it; 4207C0 stops entries with it at the next update")]
    public bool IsBoneMoveOneFrame0;

    /// <summary>What entry 1 follows: 0 nothing, 1 an entity, 2 another character, 3 the rider or the mount.</summary>
    [FieldOffset(0x80)]
    [Source("function 4205C0 stores 1 for an event (4206D0) and 3 for a time act event (420710); update 41F750 goes three ways by it")]
    public int BoneMoveKind1;

    /// <summary>Bone that entry 1 moves; -1 while it isn't known.</summary>
    [FieldOffset(0xD8)]
    [Source("function 4205C0 looks the name of the bone up, or 41F6C0 once the model is there; 41F750 skips the entry while it is negative")]
    public int BoneIndex1;

    /// <summary>Entity ID that entry 1 follows.</summary>
    [FieldOffset(0xE0)]
    [Source("update 41F750 looks the entity up with it for kinds 1 and 2 and skips the entry when it is 0")]
    public int BoneMoveEntityId1;

    /// <summary>Dummy polygon the bone of entry 1 is put on.</summary>
    [FieldOffset(0xE4)]
    [Source("inferred: update 41F750 asks the entity or partner for one position and rotation with it; 4206D0 gives 150")]
    public int BoneMoveDummyPolyId1;

    /// <summary>Entry 1 has to be asked for again in each frame.</summary>
    [FieldOffset(0xE8)]
    [Source("420710 sets it and 4206D0 clears it; 4207C0 stops entries with it at the next update")]
    public bool IsBoneMoveOneFrame1;

    /// <summary>What entry 2 follows: 0 nothing, 1 an entity, 2 another character, 3 the rider or the mount.</summary>
    [FieldOffset(0xF0)]
    [Source("function 4205C0 stores 1 for an event (4206D0) and 3 for a time act event (420710); update 41F750 goes three ways by it")]
    public int BoneMoveKind2;

    /// <summary>Bone that entry 2 moves; -1 while it isn't known.</summary>
    [FieldOffset(0x148)]
    [Source("function 4205C0 looks the name of the bone up, or 41F6C0 once the model is there; 41F750 skips the entry while it is negative")]
    public int BoneIndex2;

    /// <summary>Entity ID that entry 2 follows.</summary>
    [FieldOffset(0x150)]
    [Source("update 41F750 looks the entity up with it for kinds 1 and 2 and skips the entry when it is 0")]
    public int BoneMoveEntityId2;

    /// <summary>Dummy polygon the bone of entry 2 is put on.</summary>
    [FieldOffset(0x154)]
    [Source("inferred: update 41F750 asks the entity or partner for one position and rotation with it; 4206D0 gives 150")]
    public int BoneMoveDummyPolyId2;

    /// <summary>Entry 2 has to be asked for again in each frame.</summary>
    [FieldOffset(0x158)]
    [Source("420710 sets it and 4206D0 clears it; 4207C0 stops entries with it at the next update")]
    public bool IsBoneMoveOneFrame2;

    /// <summary>What entry 3 follows: 0 nothing, 1 an entity, 2 another character, 3 the rider or the mount.</summary>
    [FieldOffset(0x160)]
    [Source("function 4205C0 stores 1 for an event (4206D0) and 3 for a time act event (420710); update 41F750 goes three ways by it")]
    public int BoneMoveKind3;

    /// <summary>Bone that entry 3 moves; -1 while it isn't known.</summary>
    [FieldOffset(0x1B8)]
    [Source("function 4205C0 looks the name of the bone up, or 41F6C0 once the model is there; 41F750 skips the entry while it is negative")]
    public int BoneIndex3;

    /// <summary>Entity ID that entry 3 follows.</summary>
    [FieldOffset(0x1C0)]
    [Source("update 41F750 looks the entity up with it for kinds 1 and 2 and skips the entry when it is 0")]
    public int BoneMoveEntityId3;

    /// <summary>Dummy polygon the bone of entry 3 is put on.</summary>
    [FieldOffset(0x1C4)]
    [Source("inferred: update 41F750 asks the entity or partner for one position and rotation with it; 4206D0 gives 150")]
    public int BoneMoveDummyPolyId3;

    /// <summary>Entry 3 has to be asked for again in each frame.</summary>
    [FieldOffset(0x1C8)]
    [Source("420710 sets it and 4206D0 clears it; 4207C0 stops entries with it at the next update")]
    public bool IsBoneMoveOneFrame3;

    /// <summary>Riding module of the same character.</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor")]
    public CSChrRideModule* RideModule;

    /// <summary>One bit for each of the four bone moves that is active.</summary>
    [FieldOffset(0x1D8)]
    [Source("function 420750 clears the bit of an entry it stops")]
    public uint ActiveEntryMask;

    /// <summary>The skeleton of the character is there, so bone names can be looked up.</summary>
    [FieldOffset(0x1DC)]
    [Source("41F6C0 sets it after looking the bones up; 4205C0 looks bones up at once only while it is set")]
    public bool HasModelBones;

    /// <summary>Bone move in use, 0 to 3.</summary>
    [FieldOffset(0x1E0)]
    [Source("the constructor and 420750 copy two values of that entry")]
    public int CurrentEntryIndex;

    /// <summary>Entity ID of the current entry.</summary>
    [FieldOffset(0x1E4)]
    [Source("functions 4205C0 and 420750 copy it from the entry CurrentEntryIndex names")]
    public int CurrentEntityId;

    /// <summary>Dummy polygon ID of the current entry.</summary>
    [FieldOffset(0x1E8)]
    [Source("functions 4205C0 and 420750 copy it from the entry CurrentEntryIndex names")]
    public int CurrentDummyPolyId;
}
