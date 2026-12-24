using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDlcPlatformImp_forSteam</summary>
[GameClass("NS_SPRJ::CSDlcPlatformImp_forSteam", Vtable = 0x2BB6140, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSDlcPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public CSDlcPlatformImp Base;

    [FieldOffset(0x108)]
    public CCallback_CSDlcPlatformImp_forSteam_DlcInstalled_t_0 CCallback_CSDlcPlatformImp_forSteam_DlcInstalled_t_0;
}
