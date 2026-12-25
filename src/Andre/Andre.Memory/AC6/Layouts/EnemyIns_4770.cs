using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::EnemyIns points to at 0x4770. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::EnemyIns+4770")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x332)]
public unsafe struct EnemyIns_4770
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::EnemyIns+4770.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: tested for 0; set to 2.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: address passed as r9 to 3D3CE0; address passed as rcx to 3227E00.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x29)]
    public byte Unk_29;

    /// <summary>Not named yet. Seen: compared with CS::EnemyIns+4770+34; set to CS::EnemyIns+4770+34.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: copied to CS::EnemyIns+4770+30.</summary>
    [FieldOffset(0x34)]
    public uint Unk_34;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 174D670; passed as rdx to 4F4480.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: copied to CS::EnemyIns+4770+38; set to the result of 3D3CE0; compared with 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x330)]
    public byte Unk_330;

    /// <summary>Not named yet. Seen: compared with 2; set to 2; set to 0.</summary>
    [FieldOffset(0x331)]
    public byte Unk_331;
}
