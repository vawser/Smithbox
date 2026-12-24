using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBattleGroupManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBattleGroupManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBattleGroupMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
}
