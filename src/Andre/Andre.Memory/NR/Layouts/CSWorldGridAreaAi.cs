using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGridAreaAi. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldGridAreaAi", Vtable = 0x2C072B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSWorldGridAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Points to a CS::CSTeamAi</summary>
    [FieldOffset(0x38)]
    public nint TeamAi;
}
