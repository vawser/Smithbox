using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x2C09110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C8)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor")]
    public ChrIns* Owner;

    /// <summary>What controls the character: pad, AI or network.</summary>
    [FieldOffset(0x18)]
    [Source("same use as in ER, function 3993D0")]
    public ChrManipulator* Manipulator;

    /// <summary>Not named yet. Seen: set to the result of 399060; passed as rcx to 3993A0; passed as rcx to 3990B0.</summary>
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
    [Source("3A0FC0 removes that many entries from 38")]
    public uint CollisionListenerCount;

    /// <summary>Connects the bones of the ragdoll to those of the character.</summary>
    [FieldOffset(0xC0)]
    [Source("3A1190 takes it from the character's files and gives it to the ragdoll")]
    public nint RagdollMapper;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; passed as rcx to 397CB0; tested for 0.</summary>
    [FieldOffset(0xC8)]
    public ChrCtrl_C8* Unk_C8;

    /// <summary>Moves the character to a given place over a short time.</summary>
    [FieldOffset(0xD0)]
    [Source("3993D0 makes it (constructor 3C1580)")]
    public CSChrHoverWarpCtrl* HoverWarp;

    /// <summary>Movement of jumps that the AI starts.</summary>
    [FieldOffset(0xD8)]
    [Source("3993D0 makes it")]
    public CSAiJumpMoveCtrl* AiJumpMove;

    /// <summary>Lets the shown model glide after a sudden shift.</summary>
    [FieldOffset(0xE0)]
    [Source("3993D0 makes it; 399D10 resets it when the model is loaded")]
    public CSChrModelPosEasing* ModelPosEasing;

    /// <summary>Lets the shown model glide on landing at the edge of a wall.</summary>
    [FieldOffset(0xE8)]
    [Source("3993D0 makes it; 399D10 resets it when the model is loaded")]
    public CSChrModelPosEasingWallEdgeLanding* WallEdgeLandingEasing;

    /// <summary>
    /// Bit 0: IsHitDisabledByDeath. Collision is off because the character is dead (39CD80 writes it: set by the death code 3DD3D0, cleared at the revive)<br/>
    /// Bit 1: IsCollisionDisabled. An event switched the collision of the character off (39CDA0 writes it; EMEVD 2004[39] ends there (608990, 3D6550))<br/>
    /// Bit 3: IsMapHitDisabled. Doesn't collide with the map (39CFA0 writes it; EMEVD 2004[31] ends there (608E40))<br/>
    /// Bit 4: IsChrDisabled. Collision is off because the character is disabled (39CF30 writes it; called when the character is disabled or enabled (3D63D0, 3D57B0))<br/>
    /// Bit 6: IsRemoved. Collision is off because the character is taken out of the world (inferred: 39CF50 sets it, called by 3D78D0 and 3D7930)<br/>
    /// </summary>
    [FieldOffset(0xF8)]
    public byte Flags_F8;
    public readonly bool IsHitDisabledByDeath => (Flags_F8 >> 0 & 1) != 0;
    public readonly bool IsCollisionDisabled => (Flags_F8 >> 1 & 1) != 0;
    public readonly bool IsMapHitDisabled => (Flags_F8 >> 3 & 1) != 0;
    public readonly bool IsChrDisabled => (Flags_F8 >> 4 & 1) != 0;
    public readonly bool IsRemoved => (Flags_F8 >> 6 & 1) != 0;

    /// <summary>The bits of F8 in effect now.</summary>
    [FieldOffset(0xFC)]
    [Source("399D10 compares it with F8 before it changes the collision")]
    public uint AppliedCollisionFlags;

    [FieldOffset(0x110)]
    public float Unk_110;

    [FieldOffset(0x114)]
    public float Unk_114;

    [FieldOffset(0x118)]
    public float Unk_118;

    [FieldOffset(0x11C)]
    public float Unk_11C;

    /// <summary>Which kinds of objects the ragdoll collides with.</summary>
    [FieldOffset(0x134)]
    [Source("39F2C0 picks it from the team kind and state of the character; 3A1190 and 39F2C0 give it to the ragdoll")]
    public uint RagdollFilterSetting;

    /// <summary>Movement taken from the animation.</summary>
    [FieldOffset(0x188)]
    [Source("same use as in ER, function 3993D0")]
    public WalkAnim* WalkAnim;

    /// <summary>Turns the character.</summary>
    [FieldOffset(0x190)]
    [Source("3AB1F0 and 3BA5A0 create it (715B000)")]
    public ChrTurnCtrl* TurnCtrl;

    [FieldOffset(0x19C)]
    [Source("state machine 257 移動アニメパラメータID取得")]
    public int MoveAnimParamId;

    /// <summary>Position and rotation of the physics body.</summary>
    [FieldOffset(0x1C0)]
    [Source("39FF90 stores the matrix of the physics module (466620)")]
    public Matrix4x4 PhysicsMatrix;

    /// <summary>Inverse of PhysicsMatrix.</summary>
    [FieldOffset(0x200)]
    [Source("39FF90 inverts PhysicsMatrix (128000)")]
    public Matrix4x4 InversePhysicsMatrix;

    /// <summary>Position, rotation and scale of the model.</summary>
    [FieldOffset(0x240)]
    [Source("39FF90 works it out from PhysicsMatrix, offset, rotation and scale; 4D9C80 gives it to the model")]
    public Matrix4x4 ModelMatrix;

    /// <summary>Inverse of ModelMatrix.</summary>
    [FieldOffset(0x280)]
    [Source("39FF90 inverts ModelMatrix (128000)")]
    public Matrix4x4 InverseModelMatrix;

    /// <summary>Extra rotation of the model.</summary>
    [FieldOffset(0x2D0)]
    [Source("39FF90 normalises it and turns the model by it")]
    public Quaternion ModelRotationOffset;

    /// <summary>Height added to the model (metres).</summary>
    [FieldOffset(0x2E0)]
    [Source("39FF90 adds it to the height with that of the physics module")]
    public float ModelOffsetY;

    [FieldOffset(0x2E4)]
    [Source("setter 39D180; 39FF90 scales the model by it")]
    public Vector3 ModelScale;

    [FieldOffset(0x308)]
    public CSFD4LocationMtx44ChrEntity* CSFD4LocationMtx44ChrEntity;

    /// <summary>Height difference above which the feet are corrected (metres).</summary>
    [FieldOffset(0x318)]
    [Source("39D1E0 copies NpcParam.footIkErrorHeightLimit")]
    public float FootIkErrorHeightLimit;

    /// <summary>How fast the correction of the feet starts.</summary>
    [FieldOffset(0x31C)]
    [Source("39D1E0 copies NpcParam.footIkErrorOnGain")]
    public float FootIkErrorOnGain;

    /// <summary>How fast the correction of the feet stops.</summary>
    [FieldOffset(0x320)]
    [Source("39D1E0 copies NpcParam.footIkErrorOffGain")]
    public float FootIkErrorOffGain;

    /// <summary>Leans with the slope of the ground.</summary>
    [FieldOffset(0x338)]
    [Source("39C4A0 copies NpcParam.isUnduration")]
    public bool IsUndulationEnabled;

    [FieldOffset(0x339)]
    [Source("39C4A0 copies NpcParam.isUseFootIKNormalByUnduration")]
    public bool IsFootIkNormalByUndulation;

    /// <summary>Largest lean forwards and backwards (radians).</summary>
    [FieldOffset(0x33C)]
    [Source("39C4A0 copies NpcParam.forwardUndulationLimit to both")]
    public fixed float ForwardUndulationLimit[2];

    /// <summary>Largest lean to the side (radians).</summary>
    [FieldOffset(0x344)]
    [Source("39C4A0 copies NpcParam.sideUndulationLimit")]
    public float SideUndulationLimit;

    /// <summary>How fast the lean follows the ground.</summary>
    [FieldOffset(0x348)]
    [Source("39C4A0 copies NpcParam.undulationCorrectGain")]
    public float UndulationCorrectGain;

    [FieldOffset(0x34C)]
    [Source("state machine 544 斜度取得")]
    public float SlopeAngle;

    /// <summary>Which characters and navigation mesh it collides with; the value in use.</summary>
    [FieldOffset(0x3B9)]
    [Source("3AB530 and 3BA8F0 copy NpcParam.chrHitGroupAndNavimesh; 39D540 works the collision out again when it differs from 3BA")]
    public byte HitGroupAndNavmesh;

    /// <summary>HitGroupAndNavmesh of the param.</summary>
    [FieldOffset(0x3BA)]
    [Source("3AB530 and 3BA8F0 copy NpcParam.chrHitGroupAndNavimesh; 39D540 puts it back")]
    public byte DefaultHitGroupAndNavmesh;

    /// <summary>Controls the character instead of Manipulator.</summary>
    [FieldOffset(0x3C0)]
    [Source("39BCA0 returns it before Manipulator")]
    public ChrManipulator* ManipulatorOverride;
}
