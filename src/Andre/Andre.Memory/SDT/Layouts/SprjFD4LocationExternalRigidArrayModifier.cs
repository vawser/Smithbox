using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationExternalRigidArrayModifier. Passes the pose of an object on to its physics, or takes it over from there</summary>
[GameClass("NS_SPRJ::SprjFD4LocationExternalRigidArrayModifier", Vtable = 0x2B50190, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SprjFD4LocationExternalRigidArrayModifier
{
    [FieldOffset(0x0)]
    public SprjFD4LocationModifier Base;

    /// <summary>Physics of the object</summary>
    [FieldOffset(0x68)]
    [Source("F31EC0 stores its argument, ObjIns.Physics in 87D530")]
    public FrpgPhysSysIns* Physics;

    /// <summary>Pose of the object, with the number of its bones at 4</summary>
    [FieldOffset(0x70)]
    [Source("F31EC0 stores its argument, ObjIns+200 in 87D530, tested there with ASSERT m_animPose; the bone count is read at 4")]
    public nint AnimPose;

    /// <summary>Mode in force, as in RequestedMode; -1 for none yet</summary>
    [FieldOffset(0x78)]
    [Source("F322E0 copies RequestedMode here after it has set the physics up; starts at -1")]
    public int CurrentMode;

    /// <summary>Mode asked for: the object's MoveMode less one; -1 for none</summary>
    [FieldOffset(0x7C)]
    [Source("F32210 stores it; 878D50 gives 0 for MoveMode 1 of the object, 1 for 2, 2 for 3 and 3 for 4")]
    public int RequestedMode;

    /// <summary>
    /// Bit 0: IsPoseForced. The pose is passed on once even where the mode would not do it (F32230 sets it together with NeedsUpdate; F322E0 tests it (mask 01) in mode 0 and clears it at the end)<br/>
    /// Bit 1: NeedsUpdate. The pose has to be passed on again (F322E0 does nothing while it is clear and clears it; F32210 and F32230 set it (mask 02))<br/>
    /// </summary>
    [FieldOffset(0x80)]
    public byte Flags_80;
    public readonly bool IsPoseForced => (Flags_80 >> 0 & 1) != 0;
    public readonly bool NeedsUpdate => (Flags_80 >> 1 & 1) != 0;

    /// <summary>Matrix of each bone, 30 bytes (hex) each: three rows of four floats</summary>
    [FieldOffset(0x88)]
    [Source("F31EC0 allocates 30h bytes for each bone; F32020 returns one by its number")]
    public nint BoneMatrices;
}
