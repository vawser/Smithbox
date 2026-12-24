using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiNvmRepositoryImp</summary>
[GameClass("CS::CSHkAiNvmRepositoryImp", Vtable = 0x2B89188, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSHkAiNvmRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
