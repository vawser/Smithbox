using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SceneObjProxy. Handle of an object in a Scaleform scene</summary>
[GameClass("CS::SceneObjProxy", Vtable = 0x2A99BE0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SceneObjProxy
{
    [FieldOffset(0x0)]
    public ComponentProxy Base;

    /// <summary>Not named yet. Seen: copied to another object; set to CS::SceneObjProxy+20; set through 74BA00 to argument rcx, by 746580.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public CSScaleformValue ScaleformValue;
}
