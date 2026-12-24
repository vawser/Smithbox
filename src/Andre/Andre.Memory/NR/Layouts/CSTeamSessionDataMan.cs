using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTeamSessionDataManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTeamSessionDataManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x65)]
public unsafe struct CSTeamSessionDataMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x64)]
    public byte Unk_64;
}
