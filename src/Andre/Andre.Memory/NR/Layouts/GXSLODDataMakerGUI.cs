using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODDataMakerGUI. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMakerGUI")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct GXSLODDataMakerGUI
{
    /// <summary>The maker this panel controls.</summary>
    [FieldOffset(0x18)]
    [Source("1E63FE0 calls its functions")]
    public GXSLODDataMaker* Owner;

    /// <summary>Which kind of billboard is made.</summary>
    [FieldOffset(0x20)]
    [Source("1E63FE0 chooses between three kinds of meta data; 1E63E40 picks the shaders from it")]
    public int BillboardType;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x2C)]
    [Source("1E63FE0 makes it divide 360 or 90 evenly and passes it on")]
    public int AngleStep;

    /// <summary>Width and height of one capture in the second texture, in pixels.</summary>
    [FieldOffset(0x38)]
    [Source("1E63FE0 passes it twice as a size for the cross kinds only, to 1D33F40")]
    public int ProxyTileSize;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x3C)]
    [Source("1E63FE0 passes it as second value to 1D34090 and fourth to 1D33F40")]
    public int TileSize;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: passed as rdx to 1D33910.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Whether debug or normal shaders are used.</summary>
    [FieldOffset(0xD4)]
    [Source("1E63E40: 0 picks the Debug_ shaders, 1 the normal ones; 1D338F0 passes it on")]
    public int ShaderMode;
}
