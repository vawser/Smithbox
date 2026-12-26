using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x120. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+120")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ChrIns_120
{
    [FieldOffset(0x0)]
    [Source("state machine 207 武器切替状態を取得")]
    public uint WeaponSwapState;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 25DD590; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
