using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEblFileManagerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEblFileManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
