using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaAi. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaAi", Vtable = 0x2A28C38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
