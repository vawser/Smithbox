using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPhysWorld. The physics world of the game: Havok's world with what the game adds to it</summary>
[GameClass("CS::CSPhysWorld", Vtable = 0x3ACDDA8, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct CSPhysWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 51EB30 AI Lua IsLOSokAtoB; sub 1.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>
    /// Havok's physics world<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("the constructor 14A8E70 creates it with 2102E90")]
    public nint World;

    /// <summary>Turns the tag of a shape into its material and collision filter</summary>
    [FieldOffset(0x18)]
    [Source("the constructor 14A8E70 creates it, a game class made from hknpShapeTagCodec, and gives it to the world")]
    public nint ShapeTagCodec;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); returned by 14B3D50; passed as xmm0 to 292A3B0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 14B4A50.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 1E031B0; passed as rdx to 1DF7E30; used in sub with CS::CSPhysWorld+40.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: sub CS::CSPhysWorld+30; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x60)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>
    /// Tasks of the running physics step<br/>
    /// Points to a hkTaskGraph<br/>
    /// </summary>
    [FieldOffset(0x98)]
    [Source("14AACE0 fills it with the tasks of a step; 14A9DC0 frees it")]
    public nint TaskGraph;

    /// <summary>ID of the Havok material for ragdoll bodies that follow the animation; it limits their contact impulse to 5</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 14A8E70 adds a material with the contact impulse 5; 14BC320 gives it to ragdoll bodies that follow the animation")]
    public ushort KeyframedRagdollMaterialId;

    /// <summary>ID of the Havok material for ragdoll bodies that move freely; it limits their contact impulse to 5000</summary>
    [FieldOffset(0xA2)]
    [Source("constructor 14A8E70 adds a material with the contact impulse 5000; 14BC320 gives it to bodies it makes dynamic")]
    public ushort DynamicRagdollMaterialId;

    [FieldOffset(0xA8)]
    public DLPlainLightMutex DLPlainLightMutex_A8;

    [FieldOffset(0xD8)]
    public DLPlainConditionSignal DLPlainConditionSignal;

    /// <summary>Not named yet. Seen: set to the result of 175C120; passed as rdx to 175BF40 sets up or destroys CS::CSEzWorkFragment; passed as rcx to 175C210.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>
    /// Keeps bodies from catching on the edges between triangles<br/>
    /// Points to a hknpWeldingModifier<br/>
    /// </summary>
    [FieldOffset(0x100)]
    [Source("created in the constructor 14A8E70, freed in 14A9DC0")]
    public nint WeldingModifier;
}
