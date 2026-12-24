using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSExtparamResolver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSExtparamResolver", Vtable = 0x2A7B6E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSExtparamResolver
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
