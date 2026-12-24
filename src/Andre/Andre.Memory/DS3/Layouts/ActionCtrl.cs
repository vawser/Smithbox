using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ActionCtrl</summary>
[GameClass("NS_SPRJ::ActionCtrl", Vtable = 0x27C9CB0, Size = 0x638)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x638)]
public unsafe struct ActionCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public EzStateActionEvent* EzStateActionEvent;

    [FieldOffset(0x20)]
    public EzStateActionEnv* EzStateActionEnv;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x3C)]
    public byte Unk_3C;

    [FieldOffset(0x3D)]
    public byte Unk_3D;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>Bit 0: DamageAnimDisabled (state machine 349 ダメージモーション無効か)</summary>
    [FieldOffset(0x10A)]
    public byte Flags_10A;
    public readonly bool DamageAnimDisabled => (Flags_10A >> 0 & 1) != 0;

    /// <summary>
    /// Bit 7: CanSpecialTransition (state machine 271 特殊遷移可能か)<br/>
    /// Bit 8: CanSpecialTransition2 (state machine 298 特殊遷移２可能か)<br/>
    /// Bit 21: EndedByDexterityCancel (state machine 313 技量キャンセルでアニメ終了したか)<br/>
    /// </summary>
    [FieldOffset(0x10C)]
    public uint Flags_10C;
    public readonly bool CanSpecialTransition => (Flags_10C >> 7 & 1) != 0;
    public readonly bool CanSpecialTransition2 => (Flags_10C >> 8 & 1) != 0;
    public readonly bool EndedByDexterityCancel => (Flags_10C >> 21 & 1) != 0;

    [FieldOffset(0x120)]
    [Source("state machine 319 上キーを押したか？")]
    public byte IsUpPressed;

    [FieldOffset(0x121)]
    [Source("state machine 1103 スティックを傾けたか")]
    public byte IsStickTilted;

    [FieldOffset(0x177)]
    public byte Unk_177;

    [FieldOffset(0x26C)]
    public float Unk_26C;

    /// <summary>
    /// Bit 0: PlaysEmergencyStopAnim (state machine 211 緊急停止アニメ再生するか)<br/>
    /// Bit 1: PlaysRunTurnAnim (state machine 253 走り旋回アニメ再生するか)<br/>
    /// Bit 4: BowStance (state machine 226 弓構え中か)<br/>
    /// </summary>
    [FieldOffset(0x2C4)]
    public uint Flags_2C4;
    public readonly bool PlaysEmergencyStopAnim => (Flags_2C4 >> 0 & 1) != 0;
    public readonly bool PlaysRunTurnAnim => (Flags_2C4 >> 1 & 1) != 0;
    public readonly bool BowStance => (Flags_2C4 >> 4 & 1) != 0;

    [FieldOffset(0x2C8)]
    [Source("state machine 249 右手魔法か")]
    public uint RightHandMagic;

    [FieldOffset(0x2CC)]
    [Source("state machine 267 はしごアクション状態取得")]
    public sbyte LadderState;

    [FieldOffset(0x2D0)]
    [Source("state machine 204 アクションイベント番号取得")]
    public uint ActionEventId;

    [FieldOffset(0x2D4)]
    [Source("state machine 209 装備切替可能な状態か")]
    public byte CanSwapEquipment;

    [FieldOffset(0x3C4)]
    [Source("state machine 223 マップアクションIDを取得")]
    public uint MapActionId;

    /// <summary>Bit 0: CatLanding (state machine 246 猫の着地有効か)</summary>
    [FieldOffset(0x3CC)]
    public byte Flags_3CC;
    public readonly bool CatLanding => (Flags_3CC >> 0 & 1) != 0;

    [FieldOffset(0x580)]
    [Source("state machine 293 はしごの手状態を取得")]
    public byte LadderHandState;

    /// <summary>Bit 0: FloorSlide (state machine 296 床滑り降り)</summary>
    [FieldOffset(0x588)]
    public byte Flags_588;
    public readonly bool FloorSlide => (Flags_588 >> 0 & 1) != 0;

    [FieldOffset(0x5E9)]
    public byte Unk_5E9;

    [FieldOffset(0x5FC)]
    public float Unk_5FC;

    [FieldOffset(0x604)]
    public uint Unk_604;

    [FieldOffset(0x60C)]
    public byte Unk_60C;

    [FieldOffset(0x620)]
    public ulong Unk_620;
}
