using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBugReportManagerImpl. Its size isn't known: the struct ends at the last field found. Bug reports that testers leave in the world: sends them, downloads them and keeps them for each map</summary>
[GameClass("CS::CSBugReportManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCF)]
public unsafe struct CSBugReportManager
{
    /// <summary>Does the sending and downloading in the background.</summary>
    [FieldOffset(0x0)]
    [Source("constructor F1EA70 makes it with the name of the class; F20290 and F20330 give it the work")]
    public CSEzWork* Worker;

    /// <summary>Tells whether work is still running.</summary>
    [FieldOffset(0x8)]
    [Source("every new piece of work gets it, destructor F1F1A0 waits for it through FB1880")]
    public nint RunningWork;

    /// <summary>Debug menu of the bug reports.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: F1DB50 makes it with the manager as first member; its commands F1D5E0 and F1D8B0 send reports")]
    public nint DebugMenu;

    [FieldOffset(0x18)]
    [Source("first member of the vector at 20")]
    public nint ReportNamesAllocator;

    /// <summary>Titles of reports waiting to be handled.</summary>
    [FieldOffset(0x20)]
    [Source("update F1F740 compares each text of 40h bytes with the titles of the loaded reports, then empties the vector")]
    public nint ReportNamesBegin;

    [FieldOffset(0x28)]
    [Source("end of the vector that starts at ReportNamesBegin")]
    public nint ReportNamesEnd;

    [FieldOffset(0x30)]
    [Source("vector end of storage")]
    public nint ReportNamesCapacityEnd;

    [FieldOffset(0x38)]
    [Source("first member of the map at 40")]
    public nint ReportMapAllocator;

    /// <summary>Map from a packed map ID to the list of its reports.</summary>
    [FieldOffset(0x40)]
    [Source("update F1F740 looks up the packed map ID of a report and adds it to the list there")]
    public nint ReportMap;

    [FieldOffset(0x48)]
    [Source("element count of the map at ReportMap")]
    public long ReportMapCount;

    [FieldOffset(0x50)]
    [Source("first member of the list at 58")]
    public nint NewReportsAllocator;

    /// <summary>List of reports waiting to be added to ReportMap.</summary>
    [FieldOffset(0x58)]
    [Source("F1F580 and F1F670 add a report; update F1F740 empties it")]
    public nint NewReports;

    [FieldOffset(0x60)]
    [Source("element count of the list at NewReports")]
    public long NewReportCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint DLNonCopyable;

    [FieldOffset(0x98)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Not named yet. Seen: passed as rcx to F61390; tested for 0; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>The report picked at the moment.</summary>
    [FieldOffset(0xB8)]
    [Source("F20290 marks it as fixed and sends that, F22810 shows its title")]
    public nint SelectedReport;

    /// <summary>Size of the pins of the reports.</summary>
    [FieldOffset(0xC4)]
    [Source("F876D0 connects it to the setting Game.BugReport.PinSize")]
    public float PinSize;

    /// <summary>Distance up to which the text of a report shows.</summary>
    [FieldOffset(0xC8)]
    [Source("F872F0 connects it to its setting")]
    public float CommentDistance;

    /// <summary>Pins show through walls.</summary>
    [FieldOffset(0xCC)]
    [Source("F8B190 connects it to its setting PinIgnoreDepth")]
    public bool IsPinDepthIgnored;

    /// <summary>Bug reports are in use.</summary>
    [FieldOffset(0xCD)]
    [Source("F8B500; nothing is sent, downloaded or shown without it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCE)]
    public byte Unk_CE;
}
