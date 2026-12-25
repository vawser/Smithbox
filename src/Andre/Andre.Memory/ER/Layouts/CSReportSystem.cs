using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSReportSystemImp. Sends the log messages of the game to a report server or file; for development</summary>
[GameClass("CS::CSReportSystemImp", Vtable = 0x2BF99B8, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSReportSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the report system</summary>
    [FieldOffset(0x8)]
    [Source("constructor E66B50 passes it to the memory call that makes the log destination")]
    public nint Allocator;

    /// <summary>The log destination that collects the messages</summary>
    [FieldOffset(0x18)]
    [Source("updated each frame")]
    public CSLogCollectAppender* LogAppender;

    /// <summary>Text that is replaced in the messages</summary>
    [FieldOffset(0x28)]
    [Source("looked for in every message; text pointer of the string at 20")]
    public nint SearchText;

    /// <summary>Not named yet. Seen: compared with 0; passed as r8 to 122000; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Text put in its place</summary>
    [FieldOffset(0x58)]
    [Source("put in place of SearchText; text pointer of the string at 50")]
    public nint ReplacementText;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;
}
