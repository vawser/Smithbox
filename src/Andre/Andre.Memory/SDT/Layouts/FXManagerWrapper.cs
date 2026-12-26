using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FFX::FXManagerWrapper</summary>
[GameClass("FFX::FXManagerWrapper", Vtable = 0x3272648, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FXManagerWrapper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Manager of the effect library</summary>
    [FieldOffset(0x8)]
    [Source("24D05E0 creates the object of 68h bytes (1DC2D60)")]
    public nint EffectManager;

    /// <summary>Connects the effect library to the game</summary>
    [FieldOffset(0x10)]
    [Source("24D05E0 stores the adapter the game class returns, a GXFfxAdapter")]
    public nint Adapter;
}
