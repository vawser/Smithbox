using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTextureBase</summary>
[GameClass("GXBS::GXTextureBase", Vtable = 0x3249620, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXTextureBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 1DEF90; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
