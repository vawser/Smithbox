using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTeamAi</summary>
[GameClass("CS::CSTeamAi", Vtable = 0x2A21ED8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSTeamAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 34F600; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss argument xmm1); subss argument xmm1; set to 0.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 34C850; passed as rcx to 517F069; passed as rcx to E1D770.</summary>
    [FieldOffset(0x28)]
    public nint Unk_28;

    /// <summary>Not named yet. Seen: compared with a calculation with the result of 2C2A60; used in add with CS::CSTeamAi+34; set to 64h.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: add CS::CSTeamAi+30; set to 64h.</summary>
    [FieldOffset(0x34)]
    public uint Unk_34;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: copied to CS::CSTeamAi+48; set to the result of 34FDE0; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add the result of 34FDE0); compared with CS::CSTeamAi+40; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to a calculation with a calculation with argument rdx; compared with CS::CSTeamAi+48; sub CS::CSTeamAi+40.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
