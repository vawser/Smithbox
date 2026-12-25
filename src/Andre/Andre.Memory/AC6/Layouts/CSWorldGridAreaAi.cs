using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGridAreaAi</summary>
[GameClass("CS::CSWorldGridAreaAi", Vtable = 0x37BE348, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSWorldGridAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>Not named yet. Seen: passed as r8 to 66C790.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 66A430.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with ; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: returned by 66BE90 virtual CS::CSWorldGridAreaAi[90]; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public CSTeamAi* TeamAi;

    [FieldOffset(0x48)]
    public CSTeamAi* TeamAi_48;
}
