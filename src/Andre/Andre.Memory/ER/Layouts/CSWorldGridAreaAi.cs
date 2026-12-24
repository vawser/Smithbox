using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGridAreaAi. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldGridAreaAi", Vtable = 0x2A297D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSWorldGridAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Points to a CS::CSTeamAi</summary>
    [FieldOffset(0x40)]
    public nint TeamAi;
}
