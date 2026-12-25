using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCtrl", Vtable = 0x37DA4C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6D0)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character this belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 6FE690")]
    public ChrIns* Owner;

    /// <summary>Not named yet. Seen: set to the result of 39E5A0; is an index into a table; points to an object: reads its +20 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 3A3FC0; passed as rcx to 3A4170; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x20)]
    public ChrCtrl_20* Unk_20;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+40 (CS::ChrCtrl+28*); set to a new object of B8h bytes; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ChrCtrl_28* Unk_28;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+48 (CS::ChrCtrl+30*); set to a new object of 80h bytes; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x30)]
    public ChrCtrl_30* Unk_30;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+50; set to the result of 709A70; returned by 702E60 virtual CS::ChrCtrl[110].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+28 (CS::ChrCtrl+28*); points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ChrCtrl_28* Unk_40;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+30 (CS::ChrCtrl+30*); points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x48)]
    public ChrCtrl_30* Unk_48;

    /// <summary>Not named yet. Seen: copied to CS::ChrCtrl+38; passed as rcx to 2921E60; passed as rcx to 717B80.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>What controls the character: pad, AI, network and so on.</summary>
    [FieldOffset(0x58)]
    [Source("703700 stores it and gives it the Owner")]
    public ChrManipulator* Manipulator;

    /// <summary>Not named yet. Seen: set to the result of A3D598; passed as rcx to 6FDC10; passed as rcx to 6FD660.</summary>
    [FieldOffset(0x60)]
    public ChrCtrl_60* Unk_60;

    /// <summary>Ragdoll of the character; null for none.</summary>
    [FieldOffset(0x68)]
    [Source("constructor 6FE690 clears it; 704560")]
    public CSRagdollIns* Ragdoll;

    /// <summary>Not named yet. Seen: set to the result of 149F630; points to an object: reads its +18 (UInt64); passed as rcx to 149F630.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 13062D0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 13062D0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: set to the result of 8E33E0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to the result of 93EBB0; passed as rdx to 14BD830; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Connects the bones of the ragdoll to those of the character.</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: 704560 takes it from the mapping that 709A70 makes by bone names, else from ChrRes")]
    public nint RagdollMapper;

    /// <summary>Actions the character is asked to do.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 6FE690 makes it (6F9F20); 756C60 copies its states")]
    public ActionCtrl* ActionCtrl;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to a new object of E0h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x100)]
    public nint Unk_100;

    /// <summary>
    /// Movement of jumps that the AI starts.<br/>
    /// Points to a CS::CSAiJumpMoveCtrl<br/>
    /// </summary>
    [FieldOffset(0x108)]
    [Source("constructor 6FE690 makes it (53B1B0)")]
    public nint AiJumpMove;

    /// <summary>Lets the model glide after a sudden shift.</summary>
    [FieldOffset(0x110)]
    [Source("constructor 6FE690 makes it (72B8B0); 708960 uses it for the model pose")]
    public CSChrModelPosEasing* ModelPosEasing;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and BFh); bits 40h tested; compared with 80h.</summary>
    [FieldOffset(0x118)]
    public byte Unk_118;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x11D)]
    public byte Unk_11D;

    /// <summary>
    /// Bit 0: IsHitDisabledByDeath. No hit detection because it is destroyed (704C10 sets it when given 0; 74BE10 does that when the character dies)<br/>
    /// Bit 1: IsCollisionDisabled. An event switched its collision with characters off (EMEVD 2004[39] writes it (704C30))<br/>
    /// Bit 4: IsMapHitDisabled. An event switched its collision with the map off (EMEVD 2004[31] Set Character Collision writes it (704A60))<br/>
    /// Bit 6: IsChrDisabled. The character is disabled (743EB0 writes it (704D70))<br/>
    /// Bit 9: IsAttachCollisionGroupUsed. Collision uses a group of its own because it hangs on a character or carries one (76F970 of the attach module sets it for both characters (704D50); 709430 then puts the collision into another group)<br/>
    /// Bit 14: IsMissionLineCollisionDisabled. It can pass the border of the mission area (EMEVD 2004[1031] writes it (704A80))<br/>
    /// </summary>
    [FieldOffset(0x11E)]
    public ushort Flags_11E;
    public readonly bool IsHitDisabledByDeath => (Flags_11E >> 0 & 1) != 0;
    public readonly bool IsCollisionDisabled => (Flags_11E >> 1 & 1) != 0;
    public readonly bool IsMapHitDisabled => (Flags_11E >> 4 & 1) != 0;
    public readonly bool IsChrDisabled => (Flags_11E >> 6 & 1) != 0;
    public readonly bool IsAttachCollisionGroupUsed => (Flags_11E >> 9 & 1) != 0;
    public readonly bool IsMissionLineCollisionDisabled => (Flags_11E >> 14 & 1) != 0;

    /// <summary>Bits of 11E that the collision already follows.</summary>
    [FieldOffset(0x120)]
    [Source("709430 compares it with the flags, changes the collision and stores the new value")]
    public ushort AppliedCollisionFlags;

    /// <summary>Not named yet. Seen: copied to CS::CSRagdollIns+9C WantedFilterSetting; compared with 80h; passed as rdx to 709810.</summary>
    [FieldOffset(0x150)]
    public uint Unk_150;

    /// <summary>Position and rotation of the physics body.</summary>
    [FieldOffset(0x270)]
    [Source("constructor 6FE690; 7030C0 reads its position")]
    public Matrix4x4 PhysicsMatrix;

    /// <summary>Inverse of PhysicsMatrix.</summary>
    [FieldOffset(0x2B0)]
    [Source("708960 stores the inverse of PhysicsMatrix")]
    public Matrix4x4 InversePhysicsMatrix;

    /// <summary>PhysicsMatrix of the last update.</summary>
    [FieldOffset(0x2F0)]
    [Source("708960 copies PhysicsMatrix here before it changes")]
    public Matrix4x4 PreviousPhysicsMatrix;

    /// <summary>Same as PhysicsMatrix.</summary>
    [FieldOffset(0x330)]
    [Source("708960 copies the new PhysicsMatrix here")]
    public Matrix4x4 PhysicsMatrixCopy;

    /// <summary>PhysicsMatrixCopy of the last update.</summary>
    [FieldOffset(0x370)]
    [Source("708960 copies PhysicsMatrixCopy here before it changes")]
    public Matrix4x4 PreviousPhysicsMatrixCopy;

    /// <summary>Position, rotation and scale of the shown model.</summary>
    [FieldOffset(0x3B0)]
    [Source("708960 works it out with the lean, ModelScale and ModelPosEasing and copies it to the pose of the model")]
    public Matrix4x4 ModelMatrix;

    /// <summary>Inverse of ModelMatrix.</summary>
    [FieldOffset(0x3F0)]
    [Source("708960 stores the inverse of ModelMatrix")]
    public Matrix4x4 InverseModelMatrix;

    /// <summary>Scale of the model.</summary>
    [FieldOffset(0x530)]
    [Source("708960 scales ModelMatrix with it")]
    public Vector3 ModelScale;

    [FieldOffset(0x540)]
    public CSFD4LocationMtx44ChrEntity* CSFD4LocationMtx44ChrEntity;

    /// <summary>Strength of the lean with the ground.</summary>
    [FieldOffset(0x550)]
    [Source("inferred: 706CD0 sets it from the behaviour and scales the lean with it")]
    public float UndulationGain;

    /// <summary>Leans with the slope of the ground.</summary>
    [FieldOffset(0x554)]
    [Source("703700 takes it from the bit field of NpcParam; 704560 sets it with the next")]
    public bool IsUndulationEnabled;

    /// <summary>The feet are shifted on slopes.</summary>
    [FieldOffset(0x555)]
    [Source("703700 takes it from FootIKParam.isSlopeSlideOffset when the character has a row, else from the NpcParam bit")]
    public bool IsSlopeSlideOffset;

    /// <summary>Largest lean forwards and backwards (degrees).</summary>
    [FieldOffset(0x558)]
    [Source("703700 copies NpcParam.forwardUndulationLimit")]
    public float ForwardUndulationLimit;

    /// <summary>Largest lean to the side (degrees).</summary>
    [FieldOffset(0x55C)]
    [Source("703700 copies NpcParam.sideUndulationLimit")]
    public float SideUndulationLimit;

    /// <summary>How fast the lean follows the ground.</summary>
    [FieldOffset(0x56C)]
    [Source("703700 copies NpcParam.undulationCorrectGain")]
    public float UndulationCorrectGain;

    /// <summary>Control that replaces Manipulator.</summary>
    [FieldOffset(0x6B8)]
    [Source("706CD0 prefers it to Manipulator when it isn't null")]
    public ChrManipulator* ManipulatorOverride;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x6C8)]
    public nint DLNonCopyable;
}
