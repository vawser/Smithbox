using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEblFileManagerImpl. Its size isn't known: the struct ends at the last field found. Mounts the encrypted game archives data0 to data3</summary>
[GameClass("CS::CSEblFileManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEblFileManager
{
    /// <summary>The library object that mounts the archives</summary>
    [FieldOffset(0x0)]
    [Source("destructor 193770, which closes data0 to data3, frees the object here and clears it")]
    public nint EblFileManager;
}
