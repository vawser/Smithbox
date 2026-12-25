using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSDlcImp</summary>
[GameClass("CS::CSDlcImp", Vtable = 0x3B34748, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that asks the platform which DLC are owned.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 16B0480; 16B0720 and 16B0750 call it")]
    public CSDlcPlatformImp_forSteam* PlatformImp;

    /// <summary>1 for each DLC number that is installed.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 16B0480; 16B0750 fills 50 entries, 16B0C70 reads one")]
    public fixed byte InstalledDlc[50];

    /// <summary>True when the installed DLC should be checked again.</summary>
    [FieldOffset(0x42)]
    [Source("176D610 sets it on a timer")]
    public bool IsRecheckRequested;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x43)]
    public byte Unk_43;

    /// <summary>True when the title screen still has to show the message about DLC.</summary>
    [FieldOffset(0x44)]
    [Source("16B0750 clears it, 16B2550 sets it")]
    public bool IsChangeNoticePending;

    /// <summary>True once the DLC event flags were written.</summary>
    [FieldOffset(0x45)]
    [Source("16B0680 sets it, ValidateEventFlag_forSteam 16B0D70 requires it")]
    public bool IsEventFlagApplied;

    /// <summary>True once InstalledDlc was filled.</summary>
    [FieldOffset(0x46)]
    [Source("16B0750 sets it after filling InstalledDlc; 16B0F70 only compares the list with the platform when it is set")]
    public bool IsDlcListReady;
}
