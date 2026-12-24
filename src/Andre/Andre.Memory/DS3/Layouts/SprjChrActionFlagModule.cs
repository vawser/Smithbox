using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrActionFlagModule</summary>
[GameClass("NS_SPRJ::SprjChrActionFlagModule", Vtable = 0x288E098, Size = 0xBC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC8)]
public unsafe struct SprjChrActionFlagModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bit 0: IsIdle (state machine 1105 待機ステートか)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsIdle => (Flags_10 >> 0 & 1) != 0;

    [FieldOffset(0x1C)]
    [Source("state machine 236 ダメージレベル取得")]
    public uint DamageLevel;

    [FieldOffset(0x20)]
    [Source("state machine 258 ガードレベル取得")]
    public uint GuardLevel;

    [FieldOffset(0x2C)]
    [Source("state machine 284 物理属性を取得")]
    public uint PhysicalAttribute;

    [FieldOffset(0x30)]
    [Source("state machine 285 特殊属性を取得")]
    public uint SpecialAttribute;

    /// <summary>
    /// Bit 0: GeneratesAction (state machine 254 ジェネレートアクションするか)<br/>
    /// Bit 1: TurnAnimRequested (state machine 259 旋回アニメ開始要求があるか)<br/>
    /// Bit 2: WasHit (state machine 256 少しでもダメージを食らったか)<br/>
    /// Bit 3: PlaysWeakPointAnim (state machine 265 弱点か取得)<br/>
    /// Bit 5: EventAnimRequested (state machine 346 イベントアニメ再生要求があるか)<br/>
    /// </summary>
    [FieldOffset(0x44)]
    public uint Flags_44;
    public readonly bool GeneratesAction => (Flags_44 >> 0 & 1) != 0;
    public readonly bool TurnAnimRequested => (Flags_44 >> 1 & 1) != 0;
    public readonly bool WasHit => (Flags_44 >> 2 & 1) != 0;
    public readonly bool PlaysWeakPointAnim => (Flags_44 >> 3 & 1) != 0;
    public readonly bool EventAnimRequested => (Flags_44 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 0: WasHit (at animation end) (state machine 287 少しでもダメージを食らったか_アニメ終了)<br/>
    /// Bit 2: HitByHolyDamage (state machine 299 対神聖ダメージか)<br/>
    /// Bit 4: SwingHit (state machine 2004 振りが当たっているか)<br/>
    /// </summary>
    [FieldOffset(0x48)]
    public uint Flags_48;
    public readonly bool HitByHolyDamage => (Flags_48 >> 2 & 1) != 0;
    public readonly bool SwingHit => (Flags_48 >> 4 & 1) != 0;

    [FieldOffset(0x4C)]
    [Source("state machine 202 食らったダメージタイプを取得")]
    public uint LastDamageType;

    [FieldOffset(0x50)]
    [Source("state machine 222 食らったダメージ方向を取得")]
    public uint LastDamageDirection;

    /// <summary>
    /// Bit 7: IsVulnerable (state machine 325 隙か)<br/>
    /// Bit 28: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// Bit 29: AnimEnded (state machine 332 アニメが終了したか)<br/>
    /// </summary>
    [FieldOffset(0x58)]
    public uint Flags_58;
    public readonly bool IsVulnerable => (Flags_58 >> 7 & 1) != 0;
    public readonly bool CanDualCast => (Flags_58 >> 28 & 1) != 0;
    public readonly bool AnimEnded => (Flags_58 >> 29 & 1) != 0;

    [FieldOffset(0x1DC)]
    public uint Unk_1DC;

    [FieldOffset(0x208)]
    public uint Unk_208;

    [FieldOffset(0x950)]
    [Source("state machine 333 DT取得")]
    public float DeltaTime;

    [FieldOffset(0x964)]
    public byte Unk_964;

    /// <summary>
    /// Bit 8: CeremonyComplete (state machine 2017 儀式完了か)<br/>
    /// Bit 9: CeremonyAborted (state machine 2018 儀式中断か)<br/>
    /// Bit 11: LadderSlideFinished (state machine 353 はしご滑り降り完了)<br/>
    /// </summary>
    [FieldOffset(0x9CC)]
    public uint Flags_9CC;
    public readonly bool CeremonyComplete => (Flags_9CC >> 8 & 1) != 0;
    public readonly bool CeremonyAborted => (Flags_9CC >> 9 & 1) != 0;
    public readonly bool LadderSlideFinished => (Flags_9CC >> 11 & 1) != 0;
}
