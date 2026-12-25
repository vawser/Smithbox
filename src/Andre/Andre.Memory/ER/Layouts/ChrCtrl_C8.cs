using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrCtrl points to at 0xC8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+C8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D)]
public unsafe struct ChrCtrl_C8
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>
    /// Bit 5: CanSpecialTransition (state machine 271 特殊遷移可能か)<br/>
    /// Bit 15: EndedByDexterityCancel (state machine 313 技量キャンセルでアニメ終了したか)<br/>
    /// </summary>
    [FieldOffset(0x1C)]
    public uint Flags_1C;
    public readonly bool CanSpecialTransition => (Flags_1C >> 5 & 1) != 0;
    public readonly bool EndedByDexterityCancel => (Flags_1C >> 15 & 1) != 0;

    [FieldOffset(0x3C)]
    [Source("state machine 405 遷移確定時のNpcAI攻撃要求ユニークID取得")]
    public byte NpcAiAttackRequestId;
}
