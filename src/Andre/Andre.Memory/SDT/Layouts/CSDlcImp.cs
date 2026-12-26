using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDlcImp. Knows which DLC are installed. The class is left over from Dark Souls III.</summary>
[GameClass("NS_SPRJ::CSDlcImp", Vtable = 0x2BB4EE0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Part that asks Steam about the DLC.</summary>
    [FieldOffset(0x8)]
    [Source("constructor creates it; 1149B80 asks it")]
    public CSDlcPlatformImp_forSteam* PlatformImp;

    /// <summary>1 for each DLC number that is installed.</summary>
    [FieldOffset(0x10)]
    [Source("1149B80 asks for DLC numbers 0 to 49 and stores the answers")]
    public fixed byte InstalledDlc[50];

    /// <summary>True when the installed DLC should be checked again.</summary>
    [FieldOffset(0x42)]
    [Source("114A600 sets it; 114A2A0 only checks while it is set and clears it at the end")]
    public bool IsRecheckRequested;

    /// <summary>Set when DLC were installed or changed while the game runs. Nothing uses it.</summary>
    [FieldOffset(0x43)]
    [Source("cleared by 1149B80 and 114A600; set by the Steam callback 114B980 and by 1130DE0 when a new DLC is found; no function reads it")]
    public bool IsChangeNoticePending;

    /// <summary>True once the DLC event flags were written.</summary>
    [FieldOffset(0x44)]
    [Source("11489E0 sets it after writing a flag for every DLC; 114A370 only works while it is set")]
    public bool IsEventFlagApplied;

    /// <summary>0 = not mounted, 1 = mounted, 2 = a mounted DLC is gone.</summary>
    [FieldOffset(0x45)]
    [Source("1149B80 sets 1 at its end; 114A2A0 sets 2 when a DLC that was there is no longer reported, 114A600 sets 2 as well")]
    public byte DlcState;

    /// <summary>Debug menu page of the DLC.</summary>
    [FieldOffset(0x48)]
    [Source("114A7B0 creates the page \"DLC\", 114B270 removes it")]
    public nint DebugMenu;
}
