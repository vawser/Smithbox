using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgRagdollIns</summary>
[GameClass("NS_SPRJ::FrpgRagdollIns", Vtable = 0x2A08960, Size = 0x300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct FrpgRagdollIns
{
    [FieldOffset(0x0)]
    public FrpgPhysIns Base;

    /// <summary>Havok ragdoll of the character</summary>
    [FieldOffset(0x30)]
    [Source("952060 makes it, 952DB0 releases it; 9558E0 returns its number of bodies")]
    public nint RagdollInstance;

    /// <summary>The bodies' own entries in the physics world</summary>
    [FieldOffset(0x38)]
    [Source("952060 sets it up and fills it from the ragdoll")]
    public CSPhysicsAppendData AppendData;

    /// <summary>One entry for each body, which the body points to</summary>
    [FieldOffset(0x60)]
    [Source("952060 allocates 18h bytes for each body, starting with the owner; 957010 changes their flags")]
    public nint BodyEntries;

    /// <summary>One entry for each constraint, which the constraint points to</summary>
    [FieldOffset(0x68)]
    [Source("952060 places it behind BodyEntries; 957010 goes through it by the number of constraints")]
    public nint ConstraintEntries;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 95C4C0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: add a calculation with NS_SPRJ::FrpgRagdollIns+90; tested for 0; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: passed as rcx to 15F1FA0; passed as rcx to 53D500; tested for 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>
    /// Makes the bodies follow the animation<br/>
    /// Points to a hknpRagdollKeyFrameHierarchyController<br/>
    /// </summary>
    [FieldOffset(0xA8)]
    [Source("952060 creates it from the ragdoll")]
    public nint KeyFrameController;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0xBC)]
    public uint Unk_BC;

    /// <summary>Collision filter of the ragdoll</summary>
    [FieldOffset(0xC0)]
    [Source("debug menu text \"m_collisionFilter\" in 955940")]
    public int CollisionFilter;

    /// <summary>Collision filter of the character; with it each body may use the one of its RagdollParam row instead</summary>
    [FieldOffset(0xC4)]
    [Source("7E1030 stores the filter of the character control (ChrCtrl +1C4) here after giving it to the ragdoll; while this filter is asked for, 9571E0 takes each body's own from the mapper (10582C0)")]
    public int DefaultCollisionFilter;

    /// <summary>Collision filter the ragdoll is to use from its next update on</summary>
    [FieldOffset(0xC8)]
    [Source("7DC270 works it out from RagdollState and the hit flags; 957810 gives it to the bodies when it differs from CollisionFilter")]
    public int RequestedCollisionFilter;

    /// <summary>Debug: collision filter to restore when the ragdoll may collide again</summary>
    [FieldOffset(0xCC)]
    [Source("954CA0 keeps the filter in it when IsHitEnabled is switched off and brings it back when it is switched on")]
    public int SavedCollisionFilter;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 237A000; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>How the ragdoll moves: 0 follows the animation, 1 motors drive it to the animation, 2 physics, 3 fixed physics, 4 mix of animation and physics, -1 not set yet</summary>
    [FieldOffset(0xD8)]
    [Source("debug menu text \"m_ragdollBehaveType\" in 955940; 957810 and 9583E0 pick the kind of update by it and name it in their debug texts")]
    public int BehaveType;

    /// <summary>How the ragdoll shall move, same values as BehaveType</summary>
    [FieldOffset(0xDC)]
    [Source("953CF0 sets it from RagdollState, 0 to 4 with the same number; 955BC0 and 956550 change over when it differs from BehaveType")]
    public int NextBehaveType;

    /// <summary>How much of the ragdoll goes into the character's pose: 0 only the animation, 1 only the ragdoll</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu text \"Ragdoll Blend Rate\" in 955940; 95B5E0 takes the ragdoll's pose alone at 1 and leaves the animation's alone at 0; 1 at the start")]
    public float BlendRate;

    /// <summary>Seconds the last full update of the ragdoll covered</summary>
    [FieldOffset(0xE4)]
    [Source("957810 stores the time step of each full update, 955BC0 stores 1/300 at a reset; 9583E0 waits at most this long before the next one")]
    public float LastUpdateStep;

    /// <summary>Seconds since the last full update of the ragdoll</summary>
    [FieldOffset(0xE8)]
    [Source("958230 and 9583E0 add the time step; both, 957810 and the reset clear it after a full update")]
    public float TimeSinceUpdate;

    /// <summary>State of the ragdoll, same values as BehaveType</summary>
    [FieldOffset(0xEC)]
    [Source("debug menu text \"m_ragdollState\" in 955940; 953CF0 sets it: 1 from B6A7F0, 2 from 7DE190, 2 to 4 from 7E2D10")]
    public int RagdollState;

    /// <summary>Whether bodies are changed for the ragdoll's part of the step</summary>
    [FieldOffset(0xF0)]
    [Source("956550 sets it after changing the bodies, 957010 undoes the changes")]
    public bool HasBodyChanges;

    /// <summary>Whether constraints are changed for the ragdoll's part of the step</summary>
    [FieldOffset(0xF1)]
    [Source("957010 undoes the changes of the constraints while it is set")]
    public bool HasConstraintChanges;

    /// <summary>Whether the ragdoll is to be set up again from the animation</summary>
    [FieldOffset(0xF3)]
    [Source("7DDEF0 sets it when the character is moved, 9536E0 when bodies change; 957810, 958230 and 9583E0 then run 955BC0, which clears it")]
    public bool IsResetRequested;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 1); and FDh; shr 1.</summary>
    [FieldOffset(0xF4)]
    public byte Unk_F4;

    /// <summary>Connects the bodies to their RagdollParam rows, null = none</summary>
    [FieldOffset(0x130)]
    [Source("7E1030 gives it the mapper of the character control through 9573B0, 7E1390 takes it away; 959970 asks it for the RagdollParam row of a body")]
    public nint RagdollMapper;

    /// <summary>Which parts of the body can be hit, one bit for each partsHitMaskNo</summary>
    [FieldOffset(0x138)]
    [Source("959970 tests the bit RagdollParam.partsHitMaskNo in it; 956CC0 stores a new one")]
    public uint PartsHitMask;

    /// <summary>Physics body the character's position is taken from, FFFFFF = none</summary>
    [FieldOffset(0x210)]
    [Source("95A1D0 takes the first bone's body, or another one if 959430 finds a better; 958CE0 draws its last position")]
    public uint RootBodyId;

    /// <summary>For each body, whether it can be hit</summary>
    [FieldOffset(0x218)]
    [Source("95AA30 writes one byte for each body from PartsHitMask")]
    public nint BodyHitFlags;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x224)]
    public byte Unk_224;

    /// <summary>Index of the body named CultHold, -1 = none</summary>
    [FieldOffset(0x228)]
    [Source("952060 looks for a name with \"CultHold\" in it; -1 when there is none")]
    public int CultHoldBodyIndex;

    /// <summary>Index of the body named CultCenter, -1 = none</summary>
    [FieldOffset(0x22C)]
    [Source("952060 looks for a name with \"CultCenter\" in it; -1 when there is none")]
    public int CultCenterBodyIndex;

    /// <summary>Not named yet. Seen: compared with 0; is an index into a table; passed as r9 to 943FF0.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: address passed as r8 to 943800; address passed as r8 to 9507D0; address passed as r8 to 954E40.</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; compared with 0; points to an object: reads its +0 (Packed128_Float32).</summary>
    [FieldOffset(0x2E8)]
    public FrpgRagdollIns_2E8* Unk_2E8;

    /// <summary>Debug: draws the ragdoll</summary>
    [FieldOffset(0x2F0)]
    [Source("debug menu text \"Draw Ragdoll\" in 955940")]
    public bool DrawRagdoll;

    /// <summary>Debug: draws the bones of the ragdoll</summary>
    [FieldOffset(0x2F1)]
    [Source("debug menu text \"Draw Ragdoll Bone\" in 955940")]
    public bool DrawRagdollBones;

    /// <summary>Debug: numbers the bones by their body</summary>
    [FieldOffset(0x2F2)]
    [Source("debug menu text \"Draw Ragdoll Bone by BodyIndex\" in 955940")]
    public bool DrawBonesByBodyIndex;

    /// <summary>Debug: shows the RagdollParam row of each body</summary>
    [FieldOffset(0x2F4)]
    [Source("debug menu text \"Draw RagdollParamId of Pwv\" in 955940")]
    public bool DrawRagdollParamIds;

    /// <summary>Debug: whether the ragdoll collides</summary>
    [FieldOffset(0x2F5)]
    [Source("debug menu switch \"Hit Enable\" in 955940; 954CA0 gives the ragdoll filter 44 (hex) while it is off; 1 at the start")]
    public bool IsHitEnabled;

    /// <summary>Debug: draws where the ragdoll is stuck in something</summary>
    [FieldOffset(0x2F6)]
    [Source("debug menu text \"Draw Penetration Points\" in 955940")]
    public bool DrawPenetrationPoints;

    /// <summary>Debug: draws the root body's position of the frame before</summary>
    [FieldOffset(0x2F7)]
    [Source("debug menu text \"Draw Prev Root Position\" in 955940")]
    public bool DrawPrevRootPosition;

    /// <summary>Debug: body to draw, -1 = all</summary>
    [FieldOffset(0x2F8)]
    [Source("debug menu text \"DrawRigidIndex(-1:All)\" in 955940")]
    public int DrawnBodyIndex;
}
