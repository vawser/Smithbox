using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPackInheritList8. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPackInheritList8", Vtable = 0x2A38CC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSPackInheritList8
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x50)] public uint Unk_50;
}
