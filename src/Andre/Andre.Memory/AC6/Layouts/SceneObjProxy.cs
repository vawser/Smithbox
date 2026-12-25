using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SceneObjProxy</summary>
[GameClass("CS::SceneObjProxy", Vtable = 0x38E6D40, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SceneObjProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to CS::CSMenuTextField+20; copied to another object; set to argument rdx.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public CSScaleformValue ScaleformValue;
}
