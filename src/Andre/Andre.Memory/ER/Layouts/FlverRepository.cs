using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FlverRepositoryImp</summary>
[GameClass("CS::FlverRepositoryImp", Vtable = 0x2B74D08, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FlverRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
