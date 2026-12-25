using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>hkReferencedObject. Base of all counted Havok objects</summary>
[GameClass("hkReferencedObject", Vtable = 0x3C5FBA0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory size of the object and flags</summary>
    [FieldOffset(0x10)]
    [Source("member name memSizeAndFlags in the exe's reflection data")]
    public ushort MemSizeAndFlags;

    /// <summary>vtable of an embedded hkaiNavMeshSilhouetteSelector, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint hkaiNavMeshSilhouetteSelector;

    /// <summary>Not named yet. Seen: copied to hkaiNavMeshInstanceData+170; copied to hkaiVolumePathfindingUtil::FindPathInput+70; copied to hkaiNavMeshInstanceData+108.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with a calculation with hkReferencedObject+24; address passed as rdx to 1DF4570; address passed as rdx to 1E031B0.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;
}
