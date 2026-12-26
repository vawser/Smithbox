using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x260. It has no vtable, so the game doesn't tell its name. Colour the debug menu lays over an object</summary>
[GameClass("NS_SPRJ::ObjIns+260")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ObjDebugColor
{
    /// <summary>Opacity from the life timer, 0 to 1.</summary>
    [FieldOffset(0x1C)]
    [Source("882C30 lowers it in the last half second of the object's life")]
    public float LifeFade;

    /// <summary>Opacity from the fading of broken pieces, 0 to 1.</summary>
    [FieldOffset(0x20)]
    [Source("the fade of the broken pieces lowers it")]
    public float FragmentFade;

    /// <summary>The colour is used.</summary>
    [FieldOffset(0x39)]
    [Source("866180 prints it (CSObjModelColor)")]
    public bool IsColorEnabled;

    /// <summary>Colour, RGBA.</summary>
    [FieldOffset(0x40)]
    [Source("866180 prints it (CSObjModelColor)")]
    public fixed float Color[4];
}
