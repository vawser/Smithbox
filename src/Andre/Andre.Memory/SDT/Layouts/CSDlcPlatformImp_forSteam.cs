using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDlcPlatformImp_forSteam</summary>
[GameClass("NS_SPRJ::CSDlcPlatformImp_forSteam", Vtable = 0x2BB6140, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSDlcPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 114B570 virtual NS_SPRJ::CSDlcPlatformImp_forSteam[28]; set to 0; set to 2.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x108)]
    public CCallback_CSDlcPlatformImp_forSteam_DlcInstalled_t_0 CCallback_CSDlcPlatformImp_forSteam_DlcInstalled_t_0;
}
