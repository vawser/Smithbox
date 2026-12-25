using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTeamAi</summary>
[GameClass("CS::CSTeamAi", Vtable = 0x2C05760, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSTeamAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 305840; passed as rcx to 4A4885; passed as rcx to F61390.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: compared with CS::CSTeamAi+48; tested for 0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: compared with CS::CSTeamAi+40; passed as rdx to 211ADC2; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;
}
