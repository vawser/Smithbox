using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomResProxy. Link from an asset to its files and its model</summary>
[GameClass("CS::CSWorldGeomResProxy", Vtable = 0x2A8B8A8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldGeomResProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The asset.</summary>
    [FieldOffset(0x18)]
    [Source("6DC690 stores the asset")]
    public CSWorldGeomIns* Owner;

    /// <summary>Shared files of this asset model.</summary>
    [FieldOffset(0x20)]
    [Source("6DC690 stores it; the asset loads through its load states and takes model and collision from it")]
    public nint Resource;

    /// <summary>The model in the world; null while the asset has none.</summary>
    [FieldOffset(0x28)]
    [Source("model step 6CC5C0 creates it, 9F2BF0 sets its matrix; the code tests it for null before drawing")]
    public nint ModelInstance;

    /// <summary>Not named yet. Seen: is an index into a table; set to 0.</summary>
    [FieldOffset(0x30)]
    public int Unk_30;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x34)]
    public byte Unk_34;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x36)]
    public byte Unk_36;
}
