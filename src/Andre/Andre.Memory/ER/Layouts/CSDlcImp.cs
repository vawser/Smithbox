using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDlcImp</summary>
[GameClass("CS::CSDlcImp", Vtable = 0x2BDCA98, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSDlcPlatformImp_forSteam* DlcPlatformImp_forSteam;

    /// <summary>1 for each DLC number that is installed.</summary>
    [FieldOffset(0x10)]
    [Source("filled from Steam for DLC numbers 0 to 49; read by the DLC event flags")]
    public fixed byte InstalledDlc[50];

    /// <summary>True when the installed DLC should be checked again.</summary>
    [FieldOffset(0x42)]
    [Source("set by a timed check; clears once the installed DLC are asked from Steam again")]
    public bool IsRecheckRequested;

    /// <summary>True when the title screen still has to show the message about DLC.</summary>
    [FieldOffset(0x43)]
    [Source("set by the DLC checks; the title screen shows a system message and clears it")]
    public bool IsChangeNoticePending;

    /// <summary>True once the DLC event flags were written.</summary>
    [FieldOffset(0x44)]
    [Source("set by ApplyEventFlag, required by ValidateEventFlag_forSteam")]
    public bool IsEventFlagApplied;

    /// <summary>0 = not mounted, 1 = mounted, 2 = a mounted DLC is gone.</summary>
    [FieldOffset(0x45)]
    [Source("set to 1 after the DLC archives are mounted, to 2 when a mounted DLC is no longer reported")]
    public byte DlcState;
}
