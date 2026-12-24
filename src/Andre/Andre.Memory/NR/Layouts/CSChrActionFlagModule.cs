using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrActionFlagModule</summary>
[GameClass("CS::CSChrActionFlagModule", Vtable = 0x2C0C6D0, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSChrActionFlagModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Bit 0: IsIdle (state machine 1105 待機ステートか)</summary>
    [FieldOffset(0x10)] public byte Flags_10;
    public readonly bool IsIdle => (Flags_10 >> 0 & 1) != 0;
    [FieldOffset(0x1C)] [Source("state machine 236 ダメージレベル取得")] public sbyte DamageLevel;
    [FieldOffset(0x1D)] [Source("state machine 398 攻撃に設定されたダメージレベル取得")] public sbyte AttackDamageLevel;
    [FieldOffset(0x20)] [Source("state machine 258 ガードレベル取得")] public uint GuardLevel;
    [FieldOffset(0x26)] [Source("state machine 284 物理属性を取得")] public byte PhysicalAttribute;
    [FieldOffset(0x27)] [Source("state machine 285 特殊属性を取得")] public byte SpecialAttribute;
    [FieldOffset(0x28)] [Source("state machine 420 食らった攻撃のウルトゲージ増加量取得")] public uint UltimateGaugeGain;
    [FieldOffset(0x2C)] [Source("state machine 364 イベントアニメIDを取得")] public uint EventAnimId;

    /// <summary>
    /// Bit 0: GeneratesAction (state machine 254 ジェネレートアクションするか)<br/>
    /// Bit 1: WasHit (state machine 256 少しでもダメージを食らったか)<br/>
    /// Bit 2: PlaysWeakPointAnim (state machine 265 弱点アニメ再生するか)<br/>
    /// Bit 3: SuperArmorBroke (state machine 329 SAブレイクしたか)<br/>
    /// Bit 4: SubSuperArmorBroke (state machine 393 サブSAブレイクしたか)<br/>
    /// Bit 5: EventAnimRequested (state machine 346 イベントアニメ再生要求があるか)<br/>
    /// Bit 9: SummonsBuddy (state machine 255 バディ生成するか)<br/>
    /// Bit 10: SpecialSuperArmorBreak (state machine 390 特殊なSAブレイクをしたか)<br/>
    /// Bit 11: LethalDamageNegated (state machine 391 致死ダメージを無効化したか)<br/>
    /// Bit 13: AutoDodged (state machine 421 オート回避発動したか)<br/>
    /// Bit 14: MistDragonBuffTriggered (state machine 1012 ミストドラゴン永続バフが発動したか)<br/>
    /// Bit 15: NegatedWhileDefenceLowered (state machine 426 カット率低下時に確率で無効化が発動したか)<br/>
    /// </summary>
    [FieldOffset(0x30)] public uint Flags_30;
    public readonly bool GeneratesAction => (Flags_30 >> 0 & 1) != 0;
    public readonly bool WasHit => (Flags_30 >> 1 & 1) != 0;
    public readonly bool PlaysWeakPointAnim => (Flags_30 >> 2 & 1) != 0;
    public readonly bool SuperArmorBroke => (Flags_30 >> 3 & 1) != 0;
    public readonly bool SubSuperArmorBroke => (Flags_30 >> 4 & 1) != 0;
    public readonly bool EventAnimRequested => (Flags_30 >> 5 & 1) != 0;
    public readonly bool SummonsBuddy => (Flags_30 >> 9 & 1) != 0;
    public readonly bool SpecialSuperArmorBreak => (Flags_30 >> 10 & 1) != 0;
    public readonly bool LethalDamageNegated => (Flags_30 >> 11 & 1) != 0;
    public readonly bool AutoDodged => (Flags_30 >> 13 & 1) != 0;
    public readonly bool MistDragonBuffTriggered => (Flags_30 >> 14 & 1) != 0;
    public readonly bool NegatedWhileDefenceLowered => (Flags_30 >> 15 & 1) != 0;

    /// <summary>
    /// Bit 0: WasHit (at animation end) (state machine 287 少しでもダメージを食らったか_アニメ終了)<br/>
    /// Bit 2: HitByHolyDamage (state machine 299 対神聖ダメージか)<br/>
    /// Bit 3: HitByDragonBaneDamage (state machine 298 対竜特攻ダメージか)<br/>
    /// </summary>
    [FieldOffset(0x34)] public uint Flags_34;
    public readonly bool HitByHolyDamage => (Flags_34 >> 2 & 1) != 0;
    public readonly bool HitByDragonBaneDamage => (Flags_34 >> 3 & 1) != 0;
    [FieldOffset(0x38)] [Source("state machine 202 食らったダメージタイプを取得")] public uint LastDamageType;
    [FieldOffset(0x3C)] [Source("state machine 222 食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")] public ulong LastDamageDirection;
    [FieldOffset(0x44)] [Source("state machine 392 無効化したダメージ方向取得; 8 bytes read as one, encoding not traced")] public ulong NegatedDamageDirection;
    [FieldOffset(0x4C)] [Source("state machine 422 オート回避したダメージ方向取得; 8 bytes read as one, encoding not traced")] public ulong AutoDodgedDamageDirection;

    /// <summary>
    /// Bit 7: DamageAnimDisabled (state machine 349 ダメージモーション無効か)<br/>
    /// Bit 15: HookshotMode (state machine 410 フックショットモード中か)<br/>
    /// Bit 26: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// </summary>
    [FieldOffset(0x58)] public uint Flags_58;
    public readonly bool DamageAnimDisabled => (Flags_58 >> 7 & 1) != 0;
    public readonly bool HookshotMode => (Flags_58 >> 15 & 1) != 0;
    public readonly bool CanDualCast => (Flags_58 >> 26 & 1) != 0;
    [FieldOffset(0xF0)] public float Unk_F0;
    [FieldOffset(0x228)] public float Unk_228;

    /// <summary>Bit 4: LadderSlideFinished (state machine 353 はしご滑り降り完了)</summary>
    [FieldOffset(0x26C)] public uint Flags_26C;
    public readonly bool LadderSlideFinished => (Flags_26C >> 4 & 1) != 0;
}
