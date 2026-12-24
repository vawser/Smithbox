using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>TextureCube. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("TextureCube", Vtable = 0x11D78A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct TextureCube
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
