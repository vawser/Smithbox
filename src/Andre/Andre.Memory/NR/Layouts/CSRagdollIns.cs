using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRagdollIns</summary>
[GameClass("CS::CSRagdollIns", Vtable = 0x2C9F160, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSRagdollIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Havok ragdoll with the body and constraint IDs</summary>
    [FieldOffset(0x78)]
    [Source("body IDs at its +28 and constraint IDs at its +38")]
    public nint PhysicsSystem;

    [FieldOffset(0x80)]
    public CSPhysicsAppendData PhysicsAppendData;

    /// <summary>State of each body</summary>
    [FieldOffset(0xC8)]
    [Source("20h bytes per body; +1A bit 0 enabled, bit 1 forced off")]
    public nint BodyStates;

    /// <summary>State of each constraint</summary>
    [FieldOffset(0xD0)]
    [Source("DB4630 walks 20h bytes for each constraint of +78")]
    public nint ConstraintStates;

    /// <summary>Havok ragdoll of the character</summary>
    [FieldOffset(0xE0)]
    [Source("DB8A40 gets the pose of the bones from it; DB31C0 frees it")]
    public nint RagdollInstance;

    /// <summary>Collision filter setting the bodies have now</summary>
    [FieldOffset(0xE8)]
    [Source("DB5940 stores its argument here and sets it on every body")]
    public int AppliedFilterSetting;

    /// <summary>Collision filter setting asked for; applied to the bodies when it differs from AppliedFilterSetting</summary>
    [FieldOffset(0xEC)]
    [Source("3A0970 writes the wanted setting, DB5940 the applied one")]
    public int WantedFilterSetting;

    /// <summary>Not named yet. Seen: set to CS::ChrCtrl+134 RagdollFilterSetting; compared with CS::CSRagdollIns+E8 AppliedFilterSetting; compared with 26h.</summary>
    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Flags of each body</summary>
    [FieldOffset(0xF8)]
    [Source("8 bytes per body, bit value 2 tested in DB4240 and DB5940")]
    public nint BodyFlags;

    /// <summary>Not named yet. Seen: compared with 3; returned by DB5690.</summary>
    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>How the ragdoll should move: 0 follows the animation, 2 physics, 3 fixed physics, 4 physics blended with the animation; 1 does nothing</summary>
    [FieldOffset(0x114)]
    [Source("DB5800 stores it from the character's saved state, and turns 3 into 2 when +254 is set")]
    public byte MotionMode;

    /// <summary>Whether the collision filter must be set again</summary>
    [FieldOffset(0x119)]
    [Source("DB5940 clears it after updating the filter")]
    public bool IsFilterUpdatePending;

    /// <summary>Not named yet. Seen: passed as rcx to DBFAF0; set through DB5C60 to 0, by 3A1190; set through DB5C60 to CS::ChrCtrl+C0 RagdollMapper, by 3A1190.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Index of the body with its own collision filter, -1 = none</summary>
    [FieldOffset(0x1F4)]
    [Source("DB5940 compares each body index with it and treats that body apart; the constructor sets -1")]
    public int SpecialFilterBody;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1FC)]
    public byte Unk_1FC;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSIgnoreHitPartsMask; passed as rcx to 47F0E0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Places the ragdoll in the world</summary>
    [FieldOffset(0x210)]
    [Source("DB8A40 multiplies the bone positions by it")]
    public Matrix4x4 WorldTransform;

    /// <summary>Debug: draws the ragdoll bodies</summary>
    [FieldOffset(0x250)]
    [Source("DB4510 then runs DB8A40, which draws each body and, with +253, its name")]
    public bool DrawBodies;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x251)]
    public byte Unk_251;

    /// <summary>Debug: draws the bones of the ragdoll skeleton</summary>
    [FieldOffset(0x252)]
    [Source("DB4510 then runs DB9180, which draws the bones with their numbers as \"[%d]\"")]
    public bool DrawSkeleton;

    /// <summary>Debug: writes the name of each drawn body</summary>
    [FieldOffset(0x253)]
    [Source("DB8C7C tests it before DB8A40 writes the text of a body (\"部位%02d\")")]
    public bool DrawBodyNames;

    /// <summary>Debug: use normal physics where the mode asks for fixed physics</summary>
    [FieldOffset(0x254)]
    [Source("DB5850 turns motion mode 3 into 2 when it is set")]
    public bool ReplaceFixedPhysics;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x255)]
    public byte Unk_255;

    /// <summary>Not named yet. Seen: passed as rcx to 18E0D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>Not named yet. Seen: passed as rcx to 98A556; tested for 0; set to 0.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Debug: index of the only body to draw, -1 = all</summary>
    [FieldOffset(0x268)]
    [Source("DB8B90 skips the other bodies unless it is -1")]
    public int DrawnBody;

    /// <summary>Debug: index of the only bone to draw, -1 = all</summary>
    [FieldOffset(0x270)]
    [Source("DB9383 skips the other bones unless it is -1")]
    public int DrawnBone;
}
