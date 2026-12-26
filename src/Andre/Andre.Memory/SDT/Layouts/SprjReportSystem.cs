using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjReportSystemImp. Sends the log messages of the game to a report server or file; for development</summary>
[GameClass("NS_SPRJ::SprjReportSystemImp", Vtable = 0x2BC8000, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjReportSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the report system</summary>
    [FieldOffset(0x8)]
    [Source("constructor 118FC00 passes it to the memory call that makes the log destination")]
    public nint Allocator;

    /// <summary>The log destination that collects the messages</summary>
    [FieldOffset(0x18)]
    [Source("118FC00 makes it with the settings Debug.Report.Funnel; 11904E0 frees it")]
    public CSLogCollectAppender* LogAppender;
}
