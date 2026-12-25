using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMenuVisibleComponent. Part of a menu that can be shown and hidden</summary>
[GameClass("CS::CSMenuVisibleComponent", Vtable = 0x38E0048, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSMenuVisibleComponent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SceneObjProxy SceneObjProxy;

    /// <summary>True while the part is shown</summary>
    [FieldOffset(0x69)]
    [Source("C733A0 changes it only when the asked state differs and passes it to the Scaleform object")]
    public bool IsVisible;
}
