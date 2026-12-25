using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerIns points to at 0x47E0. It has no vtable, so the game doesn't tell its name. Equipment of an AC: which slots are in use and the items in them.</summary>
[GameClass("CS::PlayerIns+47E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C4)]
public unsafe struct ChrAsm
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>How the weapons are held.</summary>
    [FieldOffset(0x8)]
    [Source("B73270 reads it and gives it to the weapon code (virtual 110)")]
    public int ArmStyle;

    /// <summary>Not named yet. Seen: copied to CS::CSChrAsmModelIns+350; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Item handle of each slot, in the order of EquipParamIds.</summary>
    [FieldOffset(0x24)]
    [Source("6F5250 sets up 52 handles; 6F6010 copies them")]
    public fixed int GaitemHandles[52];

    /// <summary>Param row of each equipment slot; -1 none.</summary>
    [FieldOffset(0xF4)]
    [Source("6F6010 copies 52 values in step with GaitemHandles; 6F5460 reads one by its slot")]
    public fixed int EquipParamIds[52];
}
