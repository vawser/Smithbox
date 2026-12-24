using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrActionFlagModule</summary>
[GameClass("CS::CSChrActionFlagModule", Vtable = 0x2A34448, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSChrActionFlagModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Bit 0: IsIdle (state machine 1105 待機ステートか)</summary>
    [FieldOffset(0x10)] public byte Flags_10;
    [FieldOffset(0x1C)] [Source("state machine 236 ダメージレベル取得")] public sbyte DamageLevel;
    [FieldOffset(0x20)] [Source("state machine 258 ガードレベル取得")] public uint GuardLevel;
    [FieldOffset(0x26)] [Source("state machine 284 物理属性を取得")] public byte PhysicalAttribute;
    [FieldOffset(0x27)] [Source("state machine 285 特殊属性を取得")] public byte SpecialAttribute;
    [FieldOffset(0x28)] [Source("state machine 364 イベントアニメIDを取得")] public uint EventAnimId;

    /// <summary>
    /// Bit 0: GeneratesAction (state machine 254 ジェネレートアクションするか)<br/>
    /// Bit 1: WasHit (state machine 256 少しでもダメージを食らったか)<br/>
    /// Bit 2: PlaysWeakPointAnim (state machine 265 弱点アニメ再生するか)<br/>
    /// Bit 3: SuperArmorBroke (state machine 329 SAブレイクしたか)<br/>
    /// Bit 4: EventAnimRequested (state machine 346 イベントアニメ再生要求があるか)<br/>
    /// Bit 8: SummonsBuddy (state machine 255 バディ生成するか)<br/>
    /// </summary>
    [FieldOffset(0x2C)] public uint Flags_2C;

    /// <summary>
    /// Bit 0: WasHit (at animation end) (state machine 287 少しでもダメージを食らったか_アニメ終了)<br/>
    /// Bit 2: HitByHolyDamage (state machine 299 対神聖ダメージか)<br/>
    /// </summary>
    [FieldOffset(0x30)] public uint Flags_30;
    [FieldOffset(0x34)] [Source("state machine 202 食らったダメージタイプを取得")] public uint LastDamageType;
    [FieldOffset(0x38)] [Source("state machine 222 食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")] public ulong LastDamageDirection;

    /// <summary>
    /// Bit 8: DamageAnimDisabled (state machine 349 ダメージモーション無効か)<br/>
    /// Bit 26: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// Bit 31: AdditiveDamageBlendDisabled (state machine 336 部位・ダメージ加算ブレンド無効か)<br/>
    /// </summary>
    [FieldOffset(0x40)] public uint Flags_40;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0x1E0)] public float Unk_1E0;

    /// <summary>Bit 4: LadderSlideFinished (state machine 353 はしご滑り降り完了)</summary>
    [FieldOffset(0x220)] public uint Flags_220;
}
