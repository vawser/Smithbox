using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayEnemyIns</summary>
[GameClass("CS::ReplayEnemyIns", Vtable = 0x2C19D58, Size = 0x640)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x640)]
public unsafe struct ReplayEnemyIns
{
    [FieldOffset(0x0)]
    public EnemyIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rdx to 3BD860.</summary>
    [FieldOffset(0x620)]
    public ulong Unk_620;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x62C)]
    public uint Unk_62C;

    /// <summary>Not named yet. Seen: set to the result of 119F50; subss 0.1f; set to 1f.</summary>
    [FieldOffset(0x630)]
    public float Unk_630;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x634)]
    public byte Unk_634;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x635)]
    public ushort Unk_635;
}
