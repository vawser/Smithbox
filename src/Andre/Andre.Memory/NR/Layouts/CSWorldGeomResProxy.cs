using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomResProxy. Link from an asset to its files and its model</summary>
[GameClass("CS::CSWorldGeomResProxy", Vtable = 0x2C34068, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldGeomResProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The asset.</summary>
    [FieldOffset(0x18)]
    [Source("7179A0 stores the asset")]
    public CSWorldGeomIns* Owner;

    /// <summary>Shared files of this asset model.</summary>
    [FieldOffset(0x20)]
    [Source("7179A0 stores it; 704280 asks it for the load state (716C10)")]
    public nint Resource;

    /// <summary>The model in the world; null while the asset has none.</summary>
    [FieldOffset(0x28)]
    [Source("the update 6FCBC0 tests it for null and hands it the animation pose (AE3F70)")]
    public nint ModelInstance;

    /// <summary>Not named yet. Seen: is an index into a table; set to 0.</summary>
    [FieldOffset(0x30)]
    public int Unk_30;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x34)]
    public ushort Unk_34;

    /// <summary>Not named yet. Seen: tested for 0; set to 0; set to 1.</summary>
    [FieldOffset(0x36)]
    public byte Unk_36;
}
