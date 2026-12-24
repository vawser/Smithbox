using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaAiBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaAiBase", Vtable = 0x2C07168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWorldAreaAiBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x14)]
    public uint Unk_14;
}
