using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRagdollIns</summary>
[GameClass("CS::CSRagdollIns", Vtable = 0x2B99258, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSRagdollIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 48.</summary>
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
    [Source("20h bytes per constraint, same flag bits")]
    public nint ConstraintStates;

    /// <summary>Havok ragdoll of the character</summary>
    [FieldOffset(0xE0)]
    [Source("C78640 makes it with 1655710; C7F1A0 gets its pose with 1656320")]
    public nint RagdollInstance;

    /// <summary>Collision filter setting the bodies have now</summary>
    [FieldOffset(0xE8)]
    [Source("C7BE50 stores its argument here and sets it on every body; C7CAA0 calls it again when EC differs from this")]
    public int AppliedFilterSetting;

    /// <summary>Collision filter setting asked for; applied to the bodies when it differs from AppliedFilterSetting</summary>
    [FieldOffset(0xEC)]
    [Source("3CB210 writes the setting made from the state of the character; C7CAA0 and C81460 apply it when it differs from E8")]
    public int WantedFilterSetting;

    /// <summary>Not named yet. Seen: set to CS::ChrCtrl+124 RagdollFilterSetting; and 7Fh; set to 0.</summary>
    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Flags of each body</summary>
    [FieldOffset(0xF8)]
    [Source("8 bytes per body, bit 2 tested in C7A790")]
    public nint BodyFlags;

    /// <summary>How the ragdoll should move: 0 follows the animation, 2 physics, 3 fixed physics, 4 physics blended with the animation; 1 does nothing</summary>
    [FieldOffset(0x114)]
    [Source("C7A900 stores it and the mode to switch to (+104), and turns 3 into 2 when +254 is set; names from the debug texts in C7C680")]
    public byte MotionMode;

    /// <summary>Whether the collision filter must be set again</summary>
    [FieldOffset(0x119)]
    [Source("C7BE50 clears it after updating the filter")]
    public bool IsFilterUpdatePending;

    /// <summary>Not named yet. Seen: passed as rcx to C86410; passed as rcx to C865B0; set through C7C190 to CS::ChrCtrl+C0 RagdollMapper, by 3CB980.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Debug: ID of the body drawn in another colour, FFFFFFFFh = none</summary>
    [FieldOffset(0x1F0)]
    [Source("C7F1A0 compares the ID of each body with it and draws the match in another colour; starts at FFFFFFFFh")]
    public uint HighlightedBodyId;

    /// <summary>Index of the body with its own collision filter, -1 = none</summary>
    [FieldOffset(0x1F4)]
    [Source("body C7BE50 treats apart, -1 when none")]
    public int SpecialFilterBody;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1FC)]
    public byte Unk_1FC;

    [FieldOffset(0x200)]
    public CSIgnoreHitPartsMask* IgnoreHitPartsMask;

    /// <summary>Places the ragdoll in the world</summary>
    [FieldOffset(0x210)]
    [Source("C7F1A0 multiplies the bone positions by it")]
    public Matrix4x4 WorldTransform;

    /// <summary>Debug: draws the names of the bodies</summary>
    [FieldOffset(0x253)]
    [Source("C7F1A0 calls C7FEE0 for the names when it is set")]
    public bool DrawBodyNames;

    /// <summary>Debug: index of the only body to draw, -1 = all</summary>
    [FieldOffset(0x268)]
    [Source("C7F2B0 skips the other bodies unless it is -1")]
    public int DrawnBody;
}
