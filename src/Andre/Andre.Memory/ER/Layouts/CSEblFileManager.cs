using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEblFileManagerImpl. Mounts the encrypted game archives data0 to data3</summary>
[GameClass("CS::CSEblFileManagerImpl", Vtable = 0x29D4610, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The library object that mounts the archives</summary>
    [FieldOffset(0x8)]
    [Source("8-byte object made here and put in the global through which the archives are mounted")]
    public nint EblFileManager;
}
