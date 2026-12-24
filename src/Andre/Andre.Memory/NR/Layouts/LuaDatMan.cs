using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::LuaDatManImp. Its size isn't known: the struct ends at the last field found. The loaded AI script files.</summary>
[GameClass("CS::LuaDatManImp", Vtable = 0x2BF9EB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD4)]
public unsafe struct LuaDatMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of loaded files.</summary>
    [FieldOffset(0xA8)]
    [Source("28EB30 adds each new LuaDat, 28ECF0 removes it")]
    public nint LoadedFilesHead;

    [FieldOffset(0xB0)]
    [Source("list size beside its head")]
    public long LoadedFileCount;

    [FieldOffset(0xB8)]
    [Source("list allocator")]
    public nint UnloadAllocator;

    /// <summary>Head of the list of files that wait to be unloaded.</summary>
    [FieldOffset(0xC0)]
    [Source("28EEB0 copies the loaded files into it and frees them when the delay is over")]
    public nint UnloadingFilesHead;

    [FieldOffset(0xC8)]
    [Source("list size beside its head; 28EEB0 sets it to 0 when all are freed")]
    public long UnloadingFileCount;

    /// <summary>Frames until all files are unloaded.</summary>
    [FieldOffset(0xD0)]
    [Source("same use as in ER, function 28EEB0")]
    public int UnloadDelay;
}
