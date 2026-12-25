using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPhysSysIns. Physics of one object, such as an asset</summary>
[GameClass("CS::CSPhysSysIns", Vtable = 0x3ACC798, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSPhysSysIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Number of the object, counted up for each new one</summary>
    [FieldOffset(0x20)]
    [Source("constructor 149A670 takes it from a counter that it raises")]
    public int InstanceId;

    /// <summary>Size of the object, 1 = normal</summary>
    [FieldOffset(0x24)]
    [Source("constructor 149A670 copies its argument; 14A5340 multiplies the positions of the bodies by it")]
    public Vector3 Scale;

    /// <summary>Not named yet. Seen: passed as rdx to 1DF7E30; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>inferred: physics data of the model</summary>
    [FieldOffset(0x40)]
    [Source("constructor 149A670 stores its first argument, the data the bodies are made from")]
    public nint Resource;

    /// <summary>
    /// Havok's bodies and constraints of the object<br/>
    /// Points to a hknpPhysicsSystem<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("body IDs at its +30, constraint count at its +48 (14A37D0, 149F800)")]
    public nint PhysicsSystem;

    /// <summary>State of each body</summary>
    [FieldOffset(0x70)]
    [Source("149F800 and 14A37D0: 20h bytes for each body, at +14 bit 0 on, bit 1 forced off")]
    public nint BodyStates;

    /// <summary>State of each constraint</summary>
    [FieldOffset(0x78)]
    [Source("14A37D0: 20h bytes for each constraint, same flag bits; follows the bodies in one block (149A670)")]
    public nint ConstraintStates;

    /// <summary>Not named yet. Seen: and 1; shr 1.</summary>
    [FieldOffset(0xA0)]
    public uint Unk_A0;

    /// <summary>Not named yet. Seen: passed as rcx to 1E031B0; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
