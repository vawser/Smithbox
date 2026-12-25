using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRagdollIns. Ragdoll of a character</summary>
[GameClass("CS::CSRagdollIns", Vtable = 0x3AD0168, Size = 0x300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct CSRagdollIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Connects the bones of the character to those of the ragdoll</summary>
    [FieldOffset(0x28)]
    [Source("14BDE90 has 1DAF890 turn the pose of the animation into +78 with it")]
    public nint RagdollMapper;

    /// <summary>Not named yet. Seen: passed as rcx to 14D0CE0; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>
    /// Havok ragdoll with the body and constraint IDs<br/>
    /// Points to a hknpRagdoll<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("body IDs at its +30 and constraint IDs at its +40 (14BC320, 1494F00)")]
    public nint PhysicsSystem;

    /// <summary>State of each body</summary>
    [FieldOffset(0x60)]
    [Source("14C3830: 20h bytes for each body, at +14 bit 0 on, bit 1 forced off; 1498390 clears bit 0")]
    public nint BodyStates;

    /// <summary>State of each constraint</summary>
    [FieldOffset(0x68)]
    [Source("14C33D0 and 1498340: 20h bytes for each constraint, same flag bits")]
    public nint ConstraintStates;

    /// <summary>One byte for each body: not 0 = turned off</summary>
    [FieldOffset(0x70)]
    [Source("14C3830 forces a body off when its byte here isn't 0")]
    public nint DisabledBodies;

    /// <summary>Pose of the ragdoll's own bones</summary>
    [FieldOffset(0x78)]
    [Source("constructor 14B5810 makes it for the ragdoll's skeleton; 14BDE90 fills it in the motor mode")]
    public nint RagdollPose;

    /// <summary>
    /// Drives the bodies towards the pose of the animation<br/>
    /// Points to a hknpRagdollKeyFrameHierarchyController<br/>
    /// </summary>
    [FieldOffset(0x80)]
    [Source("14C46C0 writes the gains of RagdollParam into its list at +48; 14BDE90 runs it in the motor mode")]
    public nint MotorController;

    /// <summary>Collision filter setting the bodies have now</summary>
    [FieldOffset(0x98)]
    [Source("14C4DD0 calls the filter function again when +9C differs from it")]
    public int AppliedFilterSetting;

    /// <summary>Collision filter setting asked for; applied to the bodies when it differs from AppliedFilterSetting</summary>
    [FieldOffset(0x9C)]
    [Source("14C4DD0 and 14BDE90 pass it to the filter function (vtable +28)")]
    public int WantedFilterSetting;

    /// <summary>Whether the collision filter must be set again</summary>
    [FieldOffset(0xA0)]
    [Source("14C4DD0 applies the filter when it is set, then clears it")]
    public bool IsFilterUpdatePending;

    /// <summary>Not named yet. Seen: compared with the result of 73FD30; set to 0.</summary>
    [FieldOffset(0xA1)]
    public byte Unk_A1;

    /// <summary>Flags of each body; bit 2 = moves freely even while the ragdoll follows the animation, bit 4 = not moved by the animation</summary>
    [FieldOffset(0xA8)]
    [Source("one byte for each body: in mode 0 14BC320 makes a body with bit 2 dynamic and leaves one with bit 4 out of the animation; 14BDE90 moves those with bit 4 itself; 14C4930 tests bit 2")]
    public nint BodyFlags;

    /// <summary>How the ragdoll moves now: 0 follows the animation, 1 motors, 2 physics, 3 fixed physics, 4 physics blended with the animation</summary>
    [FieldOffset(0xB0)]
    [Source("14BDE90 branches on it with the debug texts of each mode; 14BC320 sets it to WantedMotionMode")]
    public int MotionMode;

    /// <summary>How the ragdoll should move, same values as MotionMode</summary>
    [FieldOffset(0xB4)]
    [Source("14BDE90 calls 14BC320 to switch when it differs from +B0")]
    public int WantedMotionMode;

    /// <summary>Contact of each body with the ground and its material</summary>
    [FieldOffset(0xB8)]
    [Source("14C4930 walks entries of 1Ch bytes: contact count +C, time left +10, HitMtrlParam row +14, changed +18")]
    public nint BodyContacts;

    /// <summary>Length of the last frame in which the ragdoll moved, in seconds</summary>
    [FieldOffset(0xC4)]
    [Source("14BDE90 stores the frame time after it moved the bodies; 14BC320 sets 1/300")]
    public float LastFrameTime;

    /// <summary>Seconds since the ragdoll was last moved</summary>
    [FieldOffset(0xC8)]
    [Source("14BE5D0 adds the frame time while the update is skipped; 14BDE90 clears it")]
    public float SkippedTime;

    /// <summary>Not named yet. Seen: copied to CS::ChrIns+18+24; compared with 3; compared with 2.</summary>
    [FieldOffset(0xCC)]
    public uint Unk_CC;

    /// <summary>Whether the bodies were stopped because updates were skipped</summary>
    [FieldOffset(0xD2)]
    [Source("14BE5D0 sets it when SkippedTime is over the last frame time and stops the bodies in modes 0, 1 and 4 (14C6A70); 14BDE90 clears it")]
    public bool IsStoppedBySkip;

    /// <summary>Whether the motion mode must be set up again</summary>
    [FieldOffset(0xD3)]
    [Source("14BE5D0 calls 14BC320 when it is set, also with the same mode; 14BC320 clears it")]
    public bool IsSwitchForced;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 1); and FDh; shr 1.</summary>
    [FieldOffset(0xD5)]
    public byte Unk_D5;

    /// <summary>Data that gives the RagdollParam row of each body</summary>
    [FieldOffset(0x110)]
    [Source("14D0CA0 gives the RagdollParam row of a body from it; 14C46C0 reads the gains with that row")]
    public nint RagdollParamIds;

    /// <summary>inferred: Whether bodies of the ragdoll are stuck in something and are being pushed out</summary>
    [FieldOffset(0x1A1)]
    [Source("14BDE90 stores the result of 14C5CE0 in the physics mode: true when a query finds bodies touching something and pushes them out of it (14C3BD0); when it turns false, the normal filter is applied again")]
    public bool HasStuckBodies;

    /// <summary>inferred: place of the ragdoll in the world while it moves freely</summary>
    [FieldOffset(0x1B0)]
    [Source("14BDE90 stores the place of the body at +1F0 in it in the physics mode")]
    public Matrix4x4 RootBodyTransform;

    /// <summary>inferred: ID of the body whose place stands for the ragdoll</summary>
    [FieldOffset(0x1F0)]
    [Source("14BDE90 copies the place of this body to +1B0 in the physics mode; FFFFFFh = none")]
    public uint RootBodyId;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Strength of the joints, which grows from 0 to 1 after the switch to physics</summary>
    [FieldOffset(0x200)]
    [Source("14C6500 raises it by 1/30 each frame up to 1 and writes it into each ragdoll constraint; 14BC320 sets 0")]
    public float ConstraintStrength;

    /// <summary>Not named yet. Seen: set to the result of 14AAB30; passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>Not named yet. Seen: address passed as rdx to 14BB360; address passed as rdx to 14BB2E0; address passed as rdx to 292A3B0.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Hit parts of the character that are turned off</summary>
    [FieldOffset(0x238)]
    [Source("constructor 14B5810 makes it with 8E38D0; 14C3830 turns off the bodies that 8E3CB0 finds in it")]
    public nint IgnoredHitParts;

    /// <summary>Not named yet. Seen: set to the result of 1DF9000; address passed as rdx to 1DF90E0; passed as r9 to 1DF9000.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSRagdollIns+24C; is an index into a table; set to 0.</summary>
    [FieldOffset(0x248)]
    public uint Unk_248;

    /// <summary>Not named yet. Seen: address passed as rdx to 1DF4570; and 2f; set to 80000000h.</summary>
    [FieldOffset(0x24C)]
    public uint Unk_24C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2B7)]
    public byte Unk_2B7;
}
