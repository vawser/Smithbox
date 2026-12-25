using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBugReportManagerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBugReportManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCF)]
public unsafe struct CSBugReportManager
{
    /// <summary>Does the sending and downloading in the background.</summary>
    [FieldOffset(0x0)]
    [Source("DDA110 and DD8A10 give it the work, destructor DD94A0 deletes it")]
    public CSEzWork* Worker;

    /// <summary>Tells whether work is still running.</summary>
    [FieldOffset(0x8)]
    [Source("every new piece of work gets it (DD8A10), destructor DD94A0 waits for it")]
    public nint RunningWork;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; passed as rcx to DD7D80; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    [Source("first member of the vector at 20")]
    public nint ReportNamesAllocator;

    [FieldOffset(0x38)]
    [Source("first member of the map at 40")]
    public nint ReportMapAllocator;

    /// <summary>Map from a packed map ID to the list of its reports.</summary>
    [FieldOffset(0x40)]
    [Source("destructor DD94A0 frees the map; same place as in NR")]
    public nint ReportMap;

    [FieldOffset(0x50)]
    [Source("first member of the list at 58")]
    public nint NewReportsAllocator;

    /// <summary>List of reports waiting to be added to ReportMap.</summary>
    [FieldOffset(0x58)]
    [Source("DD9AC0 and DD9B80 add a report")]
    public nint NewReports;

    [FieldOffset(0x60)]
    [Source("element count of the list at NewReports")]
    public long NewReportCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint FD4TimeTemplate_float;

    /// <summary>A report was added to NewReports.</summary>
    [FieldOffset(0xAC)]
    [Source("DD9AC0 and DD9B80 set it after adding a report")]
    public bool HasNewReports;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to E1D770; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>The report picked at the moment.</summary>
    [FieldOffset(0xB8)]
    [Source("DDA110 marks it as fixed through DD8A10")]
    public nint SelectedReport;

    /// <summary>Bug reports are in use.</summary>
    [FieldOffset(0xCD)]
    [Source("DDA110 does nothing without it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xCE)]
    public byte Unk_CE;
}
