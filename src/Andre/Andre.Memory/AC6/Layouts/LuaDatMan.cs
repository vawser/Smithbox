using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::LuaDatManImp. The loaded AI script files.</summary>
[GameClass("CS::LuaDatManImp", Vtable = 0x3787AE8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct LuaDatMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of loaded files.</summary>
    [FieldOffset(0xA8)]
    [Source("56EA90 adds each new LuaDat, 56EBD0 removes it")]
    public nint LoadedFilesHead;

    [FieldOffset(0xB0)]
    [Source("list size beside its head")]
    public long LoadedFileCount;
}
