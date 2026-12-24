using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>Texture2D</summary>
[GameClass("Texture2D", Vtable = 0x11D6FE0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct Texture2D
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a DLGR::DLTexture2D</summary>
    [FieldOffset(0x10)]
    public nint DLTexture2D;
}
