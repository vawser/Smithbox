using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CCallback&lt;CS::CSDlcPlatformImp_forSteam,DlcInstalled_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<CS::CSDlcPlatformImp_forSteam,DlcInstalled_t,0>", Vtable = 0x2CC43D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CCallback_CSDlcPlatformImp_forSteam_DlcInstalled_t_0
{
    [FieldOffset(0x0)]
    public CCallbackImpl_4 Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
