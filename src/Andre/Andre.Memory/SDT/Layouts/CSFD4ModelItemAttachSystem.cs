using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4ModelItemAttachSystem</summary>
[GameClass("NS_SPRJ::CSFD4ModelItemAttachSystem", Vtable = 0x2B54DD0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4ModelItemAttachSystem
{
    [FieldOffset(0x0)]
    public FD4ComponentAttachSystemBase Base;

    [FieldOffset(0x30)]
    public CSFD4ModelItemUpdater* CSFD4ModelItemUpdater;

    [FieldOffset(0x38)]
    public CSFD4ModelItemMaterialParamModifier* CSFD4ModelItemMaterialParamModifier;
}
