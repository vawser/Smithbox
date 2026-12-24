using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ExpbRepositoryImp</summary>
[GameClass("CS::ExpbRepositoryImp", Vtable = 0x2BA8C68, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ExpbRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
