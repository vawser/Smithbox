using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPhysSysIns</summary>
[GameClass("NS_SPRJ::FrpgPhysSysIns", Vtable = 0x2A072E0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FrpgPhysSysIns
{
    [FieldOffset(0x0)]
    public FrpgPhysIns Base;

    /// <summary>Not named yet. Seen: unpcklps NS_SPRJ::FrpgPhysSysIns+2C.</summary>
    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public float Unk_28;

    /// <summary>Not named yet. Seen: passed as xmm0 to 5A1890; used in unpcklps with NS_SPRJ::FrpgPhysSysIns+24.</summary>
    [FieldOffset(0x2C)]
    public float Unk_2C;

    /// <summary>Havok's instance of the object's bodies and constraints</summary>
    [FieldOffset(0x30)]
    [Source("944BE0 has 94E670 make it in the physics world")]
    public nint PhysicsSystem;

    /// <summary>The bodies' own entries in the physics world</summary>
    [FieldOffset(0x38)]
    [Source("944BE0 sets it up and fills it from the physics system")]
    public CSPhysicsAppendData AppendData;

    /// <summary>One entry for each body, which the body points to</summary>
    [FieldOffset(0x60)]
    [Source("944BE0 allocates 18h bytes for each body")]
    public nint BodyEntries;

    /// <summary>One entry for each constraint, which the constraint points to</summary>
    [FieldOffset(0x68)]
    [Source("944BE0 places it behind BodyEntries")]
    public nint ConstraintEntries;

    /// <summary>Not named yet. Seen: and 1; shr 1; or 2.</summary>
    [FieldOffset(0x71)]
    public byte Unk_71;
}
