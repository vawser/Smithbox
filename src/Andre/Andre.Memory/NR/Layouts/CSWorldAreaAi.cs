using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaAi. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaAi", Vtable = 0x2C07050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
