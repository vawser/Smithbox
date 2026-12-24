using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::AnibndRepositoryImp</summary>
[GameClass("CS::AnibndRepositoryImp", Vtable = 0x2BA4DD0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
