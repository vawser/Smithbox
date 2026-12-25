using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomResProxy. Its size isn't known: the struct ends at the last field found. Link from an asset to its files and its model</summary>
[GameClass("CS::CSWorldGeomResProxy")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct CSWorldGeomResProxy
{
    /// <summary>Not named yet. Seen: copied to another object; set to argument rcx; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public CSWorldGeomResProxy* Unk_8;

    /// <summary>The asset.</summary>
    [FieldOffset(0x10)]
    [Source("constructor BFA0F0 stores it")]
    public CSWorldGeomIns* Owner;

    /// <summary>Shared files of this asset model.</summary>
    [FieldOffset(0x18)]
    [Source("BFA0F0 stores it; the asset loads through its load states and takes model and collision from it")]
    public nint Resource;

    /// <summary>The model in the world; null while the asset has none.</summary>
    [FieldOffset(0x20)]
    [Source("model step BEA930 creates it, 10F5E30 sets its matrix; the code tests it for null before drawing")]
    public nint ModelInstance;

    /// <summary>Which use counter of the shared files this link holds.</summary>
    [FieldOffset(0x28)]
    [Source("BFA0F0; it picks the counter in Resource (+26C) that goes up and down")]
    public int UseCounterIndex;
}
