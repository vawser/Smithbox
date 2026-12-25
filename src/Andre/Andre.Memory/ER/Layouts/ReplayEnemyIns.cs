using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayEnemyIns</summary>
[GameClass("CS::ReplayEnemyIns", Vtable = 0x2A4DD48, Size = 0x600)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x600)]
public unsafe struct ReplayEnemyIns
{
    [FieldOffset(0x0)]
    public EnemyIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rdx to 3DF010.</summary>
    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;

    /// <summary>Not named yet. Seen: compared with 1Fh; address passed as rcx to 1DAF90; address passed as rcx to 1DAFE0.</summary>
    [FieldOffset(0x5E8)]
    public byte Unk_5E8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5EC)]
    public uint Unk_5EC;

    /// <summary>Not named yet. Seen: set to the result of 133F90; subss 0.1f; set to 1f.</summary>
    [FieldOffset(0x5F0)]
    public float Unk_5F0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5F4)]
    public byte Unk_5F4;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x5F5)]
    public ushort Unk_5F5;
}
