using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::ChrIns points to at 0x120. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+120")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ChrIns_120
{
    [FieldOffset(0x0)]
    [Source("state machine 207 武器切替状態を取得; state machine 359 武器切替状態を取得")]
    public uint WeaponSwapState;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
