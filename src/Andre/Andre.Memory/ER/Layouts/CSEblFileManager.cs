using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEblFileManagerImpl</summary>
[GameClass("CS::CSEblFileManagerImpl", Vtable = 0x29D4610, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
