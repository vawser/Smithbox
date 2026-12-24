using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::LuaDatManImp. The loaded AI script files.</summary>
[GameClass("CS::LuaDatManImp", Vtable = 0x2A07D68, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct LuaDatMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of loaded files.</summary>
    [FieldOffset(0xA8)]
    [Source("2E12D0 adds each new LuaDat, 2E1490 removes it")]
    public nint LoadedFilesHead;

    [FieldOffset(0xB0)]
    [Source("list size beside its head")]
    public long LoadedFileCount;

    [FieldOffset(0xB8)]
    [Source("list allocator")]
    public nint UnloadAllocator;

    /// <summary>Head of the list of files that wait to be unloaded.</summary>
    [FieldOffset(0xC0)]
    [Source("2E17C0 copies the loaded files into it and frees them when the delay is over")]
    public nint UnloadingFilesHead;

    [FieldOffset(0xC8)]
    [Source("list size beside its head")]
    public long UnloadingFileCount;

    /// <summary>Frames until all files are unloaded.</summary>
    [FieldOffset(0xD0)]
    [Source("50F220 sets it to 5, 2E17C0 counts it down on each call")]
    public int UnloadDelay;
}
