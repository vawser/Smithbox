using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSTargetBankManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSTargetBankManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSTargetBankManager
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: copied to CSTargetBankManager+10; set to the result of 5E6490; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with CSTargetBankManager+8; compared with a calculation with CSTargetBankManager+8; compared with CSTargetBankManager+18.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with CSTargetBankManager+10; sub CSTargetBankManager+8; sub CSTargetBankManager+10.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with CSTargetBankManager+24.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSTargetBankManager+24); set to 0.</summary>
    [FieldOffset(0x24)]
    public float Unk_24;
}
