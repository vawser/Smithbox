using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLAppender. Destination of log messages</summary>
[GameClass("DLLG::DLAppender", Vtable = 0x2DD6910, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLAppender
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The layout that turns messages into text</summary>
    [FieldOffset(0x8)]
    [Source("1A63380 stores the default layout; 1A92650 and 1A925B0 ask it for the text")]
    public DLLayout* Layout;

    /// <summary>Allocator of the name of the log destination</summary>
    [FieldOffset(0x10)]
    [Source("1A63380 constructs it from its argument")]
    public nint NameAllocator;

    /// <summary>The name of the log destination, if NameCapacity is 7; else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x18)]
    [Source("1A63380 constructs it from its argument")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the name of the log destination</summary>
    [FieldOffset(0x28)]
    [Source("1A63380 constructs it from its argument")]
    public ulong NameLength;

    /// <summary>Most letters the buffer of the name of the log destination can hold; 7 while it is kept inside</summary>
    [FieldOffset(0x30)]
    [Source("1A63380 constructs it from its argument")]
    public ulong NameCapacity;
}
