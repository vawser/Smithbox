using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>TextureCube</summary>
[GameClass("TextureCube", Vtable = 0xF53DA8, Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct TextureCube
{
    [FieldOffset(0x0)]
    public uint Vtable;

    /// <summary>Points to a DLGR::DLTextureCube</summary>
    [FieldOffset(0xC)]
    public uint DLTextureCube;
}
