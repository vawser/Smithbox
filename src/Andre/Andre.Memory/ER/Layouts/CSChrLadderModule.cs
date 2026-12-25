using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrLadderModule. Ladder the character is on</summary>
[GameClass("CS::CSChrLadderModule", Vtable = 0x2A3D2B0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrLadderModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: copied to another object; set to -1.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    [Source("state machine 267 はしごアクション状態取得")]
    public sbyte LadderState;

    /// <summary>Bit 1: IsLadderActionReady. The behaviour script says that the next ladder step may start (behaviour script act 134)</summary>
    [FieldOffset(0x40)]
    public byte Flags_40;
    public readonly bool IsLadderActionReady => (Flags_40 >> 1 & 1) != 0;

    /// <summary>Not named yet. Seen: bits 1 tested; and FCh.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;
}
