using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x2A2E6B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B8)]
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

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ChrCtrl_C8* Unk_C8;

    [FieldOffset(0xD0)]
    public ChrCtrl_D0* Unk_D0;

    [FieldOffset(0xD8)]
    public CSAiJumpMoveCtrl* AiJumpMoveCtrl;

    [FieldOffset(0xE0)]
    public CSChrModelPosEasing* ChrModelPosEasing;

    /// <summary>
    /// Bit 1: IsCollisionDisabled (EMEVD 2004[39] Change Character Collision State (3C7FB0))<br/>
    /// Bit 3: IsMapHitDisabled. Doesn't collide with the map (EMEVD 2004[31] Set Character MapHit (3C8180))<br/>
    /// Bit 4: IsChrDisabled. Collision is off because the character is disabled (3C8110)<br/>
    /// </summary>
    [FieldOffset(0xF0)]
    public byte Flags_F0;
    public readonly bool IsCollisionDisabled => (Flags_F0 >> 1 & 1) != 0;
    public readonly bool IsMapHitDisabled => (Flags_F0 >> 3 & 1) != 0;
    public readonly bool IsChrDisabled => (Flags_F0 >> 4 & 1) != 0;

    /// <summary>The bits of F0 in effect now.</summary>
    [FieldOffset(0xF4)]
    [Source("compared with F0 before the collision is changed")]
    public uint AppliedCollisionFlags;

    [FieldOffset(0x100)]
    public float Unk_100;

    [FieldOffset(0x104)]
    public float Unk_104;

    [FieldOffset(0x108)]
    public float Unk_108;

    [FieldOffset(0x10C)]
    public float Unk_10C;

    [FieldOffset(0x124)]
    public uint Unk_124;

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

    /// <summary>Controls the character instead of Manipulator.</summary>
    [FieldOffset(0x3B0)]
    [Source("3C6F50 returns it before Manipulator")]
    public ChrManipulator* ManipulatorOverride;
}
