using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetSearchSys. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetSearchSys", Vtable = 0x2A20420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSTargetSearchSys
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
