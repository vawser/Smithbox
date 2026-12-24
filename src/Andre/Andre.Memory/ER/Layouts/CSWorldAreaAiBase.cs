using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaAiBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaAiBase", Vtable = 0x2A28E10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A)]
public unsafe struct CSWorldAreaAiBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;
}
