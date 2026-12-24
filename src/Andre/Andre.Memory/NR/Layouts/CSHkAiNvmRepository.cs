using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiNvmRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiNvmRepositoryImp", Vtable = 0x2C99430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiNvmRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
