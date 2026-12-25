using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrCtrl</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x2A2E6B0, Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor")]
    public ChrIns* Owner;

    /// <summary>What controls the character: pad, AI or network.</summary>
    [FieldOffset(0x18)]
    [Source("setter 3C81E0; 3C6F50 returns it unless ManipulatorOverride is set")]
    public ChrManipulator* Manipulator;

    /// <summary>Not named yet. Seen: set to the result of 3C48F0; passed as rcx to 3C4940; passed as rcx to 3C4CD0.</summary>
    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x28)]
    [Source("constructor")]
    public CSRagdollIns* Ragdoll;

    /// <summary>Points to a CS::CSChrCollisionListner</summary>
    [FieldOffset(0x30)]
    public nint ChrCollisionListner;

    /// <summary>Number of listeners in use from 38 on.</summary>
    [FieldOffset(0xB8)]
    [Source("3CB7E0 removes that many entries from 38")]
    public uint CollisionListenerCount;

    /// <summary>Connects the bones of the ragdoll to those of the character.</summary>
    [FieldOffset(0xC0)]
    [Source("3CB980 takes it from the character's files (4CB0A0), checks its bone count and gives it to the ragdoll (C7C190)")]
    public nint RagdollMapper;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; passed as rcx to 3C38F0; tested for 0.</summary>
    [FieldOffset(0xC8)]
    public ChrCtrl_C8* Unk_C8;

    /// <summary>Moves the character to a given place over a short time.</summary>
    [FieldOffset(0xD0)]
    [Source("3C4D60 makes it (constructor 3E254E)")]
    public CSChrHoverWarpCtrl* HoverWarp;

    /// <summary>Movement of jumps that the AI starts.</summary>
    [FieldOffset(0xD8)]
    [Source("3C4D60 makes it")]
    public CSAiJumpMoveCtrl* AiJumpMove;

    /// <summary>Lets the shown model glide after a sudden shift.</summary>
    [FieldOffset(0xE0)]
    [Source("3C4D60 makes it; 3C5630 resets it when the model is loaded")]
    public CSChrModelPosEasing* ModelPosEasing;

    /// <summary>
    /// Bit 0: IsHitDisabledByDeath. Collision is off because the character is dead (3C7F90 writes it: set by the death code 3FCE20, cleared at the revives 3F5790, 3F59C0 and 3FCC60)<br/>
    /// Bit 1: IsCollisionDisabled (EMEVD 2004[39] Change Character Collision State (3C7FB0))<br/>
    /// Bit 3: IsMapHitDisabled. Doesn't collide with the map (EMEVD 2004[31] Set Character MapHit (3C8180))<br/>
    /// Bit 4: IsChrDisabled. Collision is off because the character is disabled (3C8110)<br/>
    /// Bit 6: IsRemoved. Collision is off because the character is taken out of the world (inferred: 3C8130 sets it, called by 3F79C0 and 3F7A00)<br/>
    /// </summary>
    [FieldOffset(0xF0)]
    public byte Flags_F0;
    public readonly bool IsHitDisabledByDeath => (Flags_F0 >> 0 & 1) != 0;
    public readonly bool IsCollisionDisabled => (Flags_F0 >> 1 & 1) != 0;
    public readonly bool IsMapHitDisabled => (Flags_F0 >> 3 & 1) != 0;
    public readonly bool IsChrDisabled => (Flags_F0 >> 4 & 1) != 0;
    public readonly bool IsRemoved => (Flags_F0 >> 6 & 1) != 0;

    /// <summary>The bits of F0 in effect now.</summary>
    [FieldOffset(0xF4)]
    [Source("compared with F0 before the collision is changed")]
    public uint AppliedCollisionFlags;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrCtrl+100).</summary>
    [FieldOffset(0x100)]
    public float Unk_100;

    [FieldOffset(0x104)]
    public float Unk_104;

    [FieldOffset(0x108)]
    public float Unk_108;

    [FieldOffset(0x10C)]
    public float Unk_10C;

    /// <summary>Which kinds of objects the ragdoll collides with.</summary>
    [FieldOffset(0x124)]
    [Source("3C9E00 picks it from the team kind and state of the character; 3CB980 and 3C9E00 give it to the ragdoll")]
    public uint RagdollFilterSetting;

    /// <summary>Movement taken from the animation.</summary>
    [FieldOffset(0x178)]
    [Source("3D16D0 creates it; getter 3C7660")]
    public WalkAnim* WalkAnim;

    /// <summary>Turns the character.</summary>
    [FieldOffset(0x180)]
    [Source("3D16D0 and 3DDFF0 create it (3C3C60)")]
    public ChrTurnCtrl* TurnCtrl;

    [FieldOffset(0x18C)]
    [Source("state machine 257 移動アニメパラメータID取得")]
    public int MoveAnimParamId;

    /// <summary>Position and rotation of the physics body.</summary>
    [FieldOffset(0x1B0)]
    [Source("3CA960 stores the matrix of the physics module (45EB80)")]
    public Matrix4x4 PhysicsMatrix;

    /// <summary>Inverse of PhysicsMatrix.</summary>
    [FieldOffset(0x1F0)]
    [Source("3CA960 inverts PhysicsMatrix (1490B0)")]
    public Matrix4x4 InversePhysicsMatrix;

    /// <summary>Position, rotation and scale of the model.</summary>
    [FieldOffset(0x230)]
    [Source("3CA960 works it out from PhysicsMatrix, offset, rotation and scale; 4CF7D0 gives it to the model")]
    public Matrix4x4 ModelMatrix;

    /// <summary>Inverse of ModelMatrix.</summary>
    [FieldOffset(0x270)]
    [Source("3CA960 inverts ModelMatrix (1490B0)")]
    public Matrix4x4 InverseModelMatrix;

    /// <summary>Extra rotation of the model.</summary>
    [FieldOffset(0x2C0)]
    [Source("3CA960 normalises it and turns the model by it")]
    public Quaternion ModelRotationOffset;

    /// <summary>Height added to the model (metres).</summary>
    [FieldOffset(0x2D0)]
    [Source("3CA960 adds it to the height with that of the physics module")]
    public float ModelOffsetY;

    [FieldOffset(0x2D4)]
    [Source("setter 3C8360; 3CA960 scales the model by it")]
    public Vector3 ModelScale;

    [FieldOffset(0x2F8)]
    public CSFD4LocationMtx44ChrEntity* CSFD4LocationMtx44ChrEntity;

    /// <summary>Height difference above which the feet are corrected (metres).</summary>
    [FieldOffset(0x308)]
    [Source("3C83C0 copies NpcParam.footIkErrorHeightLimit")]
    public float FootIkErrorHeightLimit;

    /// <summary>How fast the correction of the feet starts.</summary>
    [FieldOffset(0x30C)]
    [Source("3C83C0 copies NpcParam.footIkErrorOnGain")]
    public float FootIkErrorOnGain;

    /// <summary>How fast the correction of the feet stops.</summary>
    [FieldOffset(0x310)]
    [Source("3C83C0 copies NpcParam.footIkErrorOffGain")]
    public float FootIkErrorOffGain;

    /// <summary>Leans with the slope of the ground.</summary>
    [FieldOffset(0x328)]
    [Source("3C76E0 copies NpcParam.isUnduration")]
    public bool IsUndulationEnabled;

    [FieldOffset(0x329)]
    [Source("3C76E0 copies NpcParam.isUseFootIKNormalByUnduration")]
    public bool IsFootIkNormalByUndulation;

    /// <summary>Largest lean forwards and backwards (radians).</summary>
    [FieldOffset(0x32C)]
    [Source("3C76E0 copies NpcParam.forwardUndulationLimit to both")]
    public fixed float ForwardUndulationLimit[2];

    /// <summary>Largest lean to the side (radians).</summary>
    [FieldOffset(0x334)]
    [Source("3C76E0 copies NpcParam.sideUndulationLimit")]
    public float SideUndulationLimit;

    /// <summary>How fast the lean follows the ground.</summary>
    [FieldOffset(0x338)]
    [Source("3C76E0 copies NpcParam.undulationCorrectGain")]
    public float UndulationCorrectGain;

    [FieldOffset(0x33C)]
    [Source("state machine 544 斜度取得")]
    public float SlopeAngle;

    /// <summary>Which characters and navigation mesh it collides with; the value in use.</summary>
    [FieldOffset(0x3A9)]
    [Source("3D1A30 and 3DE370 copy NpcParam.chrHitGroupAndNavimesh; 3C8620 picks the collision filter with it")]
    public byte HitGroupAndNavmesh;

    /// <summary>HitGroupAndNavmesh of the param.</summary>
    [FieldOffset(0x3AA)]
    [Source("3D1A30 and 3DE370 copy NpcParam.chrHitGroupAndNavimesh; 3C8620 reads it")]
    public byte DefaultHitGroupAndNavmesh;

    /// <summary>Controls the character instead of Manipulator.</summary>
    [FieldOffset(0x3B0)]
    [Source("3C6F50 returns it before Manipulator")]
    public ChrManipulator* ManipulatorOverride;
}
