using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformLoader</summary>
[GameClass("NS_SPRJ::SprjScaleformLoader", Vtable = 0x2BA1E00, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjScaleformLoader
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 2098F70; set to Scaleform::RefCountImplCore+0; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 20B2EE0 sets up or destroys Scaleform::RefCountImplCore; passed as rdx to 20C20D0 sets up or destroys Scaleform::RefCountImplCore; passed as rcx to 2098F70.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
