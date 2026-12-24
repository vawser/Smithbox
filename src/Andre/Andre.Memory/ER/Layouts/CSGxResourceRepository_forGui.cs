using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGxResourceRepository_forGui</summary>
[GameClass("CS::CSGxResourceRepository_forGui", Vtable = 0x2B74190, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSGxResourceRepository_forGui
{
    [FieldOffset(0x0)]
    public GXGUIResourceRepository Base;

    /// <summary>vtable of an embedded GXBS::IGXTextureRepository, whose own fields aren't traced</summary>
    [FieldOffset(0x258)]
    public nint IGXTextureRepository;
}
