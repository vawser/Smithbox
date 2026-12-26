using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEblFileManagerImpl. Mounts the encrypted game archives (data1 to data5)</summary>
[GameClass("NS_SPRJ::CSEblFileManagerImpl", Vtable = 0x29936D8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The library object that mounts the archives</summary>
    [FieldOffset(0x8)]
    [Source("6E0DC0 makes it and mounts the archives through it; 6E1830 frees it")]
    public nint EblFileManager;
}
