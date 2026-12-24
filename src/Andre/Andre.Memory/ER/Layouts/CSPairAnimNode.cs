using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPairAnimNode. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x2A4DBF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSPairAnimNode
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x40)] public uint Unk_40;
}
