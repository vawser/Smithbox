using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrLadderModule</summary>
[GameClass("CS::CSChrLadderModule", Vtable = 0x2C12B50, Size = 0x50)]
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

    /// <summary>Not named yet. Seen: bits 1 tested; and FCh.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;
}
