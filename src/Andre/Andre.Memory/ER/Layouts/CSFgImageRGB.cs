using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgImageRGB</summary>
[GameClass("CS::CSFgImageRGB", Vtable = 0x29D3630, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSFgImageRGB
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
