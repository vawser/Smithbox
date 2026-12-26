using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRemoImp. Access to the cutscene manager.</summary>
[GameClass("NS_SPRJ::SprjRemoImp", Vtable = 0x2B41520, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSRemo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("ED1910 and the other getters go through it")]
    public SprjRemoMan* RemoMan;

    /// <summary>Page in the debug menu.</summary>
    [FieldOffset(0x10)]
    [Source("ED21C0 makes it")]
    public nint DebugMenu;

    /// <summary>First part of the map ID for the cutscene preview.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu ED1D30, ED1CD0 makes a map ID from the four numbers")]
    public int PreviewMapArea;

    /// <summary>Second part of the map ID.</summary>
    [FieldOffset(0x1C)]
    [Source("debug menu ED1D30, ED1CD0")]
    public int PreviewMapBlock;

    /// <summary>Third part of the map ID.</summary>
    [FieldOffset(0x20)]
    [Source("debug menu ED1D30, ED1CD0")]
    public int PreviewMapRegion;

    /// <summary>Fourth part of the map ID.</summary>
    [FieldOffset(0x24)]
    [Source("debug menu ED1D30, ED1CD0")]
    public int PreviewMapIndex;

    /// <summary>Cutscene number for the preview.</summary>
    [FieldOffset(0x28)]
    [Source("debug menu ED1D30, 0 to 9999")]
    public int PreviewRemoNumber;

    [FieldOffset(0x2C)]
    [Source("ED1C70 writes the first part of a map ID, at most 99")]
    public int MapArea;

    [FieldOffset(0x30)]
    [Source("ED1C70 writes the second part of a map ID, at most 99")]
    public int MapBlock;

    [FieldOffset(0x34)]
    [Source("ED1C70 writes the third part of a map ID, at most 99")]
    public int MapRegion;

    [FieldOffset(0x38)]
    [Source("ED1C70 writes the fourth part of a map ID, at most 99")]
    public int MapIndex;
}
