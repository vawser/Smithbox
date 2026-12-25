using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerIns points to at 0x47E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerIns+47E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E30)]
public unsafe struct PlayerIns_47E8
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::PlayerIns+47E8.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: dec; set to 2.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; address passed as r8 to 3227E00; address passed as r8 to 292A3B0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>Not named yet. Seen: compared with 2; compared with 0; set to 2.</summary>
    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x2B)]
    public byte Unk_2B;

    /// <summary>Not named yet. Seen: compared with the result of B8F510; or; set to 0.</summary>
    [FieldOffset(0x2D)]
    public byte Unk_2D;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2E)]
    public byte Unk_2E;

    /// <summary>Not named yet. Seen: compared with CS::PlayerIns+47E8+3C; set to CS::PlayerIns+47E8+3C.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+38.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 174D670; passed as rdx to 4F4480.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+40; compared with 0; points to an object: reads its +88 (UInt8).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 174D670; passed as rdx to 4F4480.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+50; compared with 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+60; set to 0.</summary>
    [FieldOffset(0x64)]
    public uint Unk_64;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+68; set to 0.</summary>
    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+70; set to 0.</summary>
    [FieldOffset(0x74)]
    public uint Unk_74;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+78; set to 0.</summary>
    [FieldOffset(0x79)]
    public byte Unk_79;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+7C; passed as xmm0 to 45D260.</summary>
    [FieldOffset(0x8C)]
    public Vector4 Unk_8C;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+47E8+9C; set to 0.</summary>
    [FieldOffset(0xA0)]
    public uint Unk_A0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 4F4480.</summary>
    [FieldOffset(0xEB8)]
    public ulong Unk_EB8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xEE0)]
    public ulong Unk_EE0;

    /// <summary>Not named yet. Seen: set to the result of 167D910; compared with the result of 167D910.</summary>
    [FieldOffset(0x2E28)]
    public ulong Unk_2E28;
}
