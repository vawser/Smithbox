using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEblFileManagerImpl. Mounts the encrypted game archives data0 to data3</summary>
[GameClass("CS::CSEblFileManagerImpl", Vtable = 0x3724170, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The library object that mounts the archives</summary>
    [FieldOffset(0x8)]
    [Source("8-byte object made here and put in the global through which the archives are mounted; seen in 3CD0E0 and 3CD9B0")]
    public nint EblFileManager;
}
