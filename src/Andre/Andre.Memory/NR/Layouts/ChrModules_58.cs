using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns+1B8 points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+1B8+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct ChrModules_58
{
    [FieldOffset(0x20)]
    [Source("state machine 251 特殊待機アニメID取得")]
    public uint SpecialIdleAnimId;
}
