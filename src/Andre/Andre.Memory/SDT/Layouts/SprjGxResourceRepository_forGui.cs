using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGxResourceRepository_forGui</summary>
[GameClass("NS_SPRJ::SprjGxResourceRepository_forGui", Vtable = 0x2B5C010, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct SprjGxResourceRepository_forGui
{
    [FieldOffset(0x0)]
    public GXGUIResourceRepository Base;

    /// <summary>vtable of an embedded GXBS::IGXTextureRepository, whose own fields aren't traced</summary>
    [FieldOffset(0x228)]
    public nint IGXTextureRepository;
}
