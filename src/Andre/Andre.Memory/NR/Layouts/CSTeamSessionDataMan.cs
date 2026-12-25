using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTeamSessionDataManImp. Its size isn't known: the struct ends at the last field found. Data the members of a party send each other</summary>
[GameClass("CS::CSTeamSessionDataManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x66)]
public unsafe struct CSTeamSessionDataMan
{
    /// <summary>The job that runs now.</summary>
    [FieldOffset(0x0)]
    [Source("80D540 and 80D6C0 run it")]
    public nint RunningJob;

    /// <summary>The own data as last sent to the party.</summary>
    [FieldOffset(0x8)]
    [Source("DFA270 compares the own data with it, sends the data in packet 93h if they differ and copies them here")]
    public fixed byte LastSentData[56];

    /// <summary>The party or its session has changed since the last update.</summary>
    [FieldOffset(0x64)]
    [Source("DFFDB0 sets it when a member is added, DF5020 and the clean-up DF6350 set it too; the matching job DFA590 ends early with it, update DFA270 clears it")]
    public bool HasPartyChanged;

    /// <summary>Packets of that kind received since the last clear.</summary>
    [FieldOffset(0x65)]
    [Source("inferred: DD9F20 raises it for a packet 5Bh, DFACD0 clears it")]
    public byte ReceivedAnswerCount;
}
