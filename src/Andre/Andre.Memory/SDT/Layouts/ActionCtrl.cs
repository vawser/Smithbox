using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ActionCtrl</summary>
[GameClass("NS_SPRJ::ActionCtrl", Vtable = 0x29D1148, Size = 0x5B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5B8)]
public unsafe struct ActionCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Bit 0: DamageAnimDisabled (state machine 349 ダメージモーション無効か)</summary>
    [FieldOffset(0x8A)]
    public byte Flags_8A;
    public readonly bool DamageAnimDisabled => (Flags_8A >> 0 & 1) != 0;

    /// <summary>
    /// Bit 7: CanSpecialTransition (state machine 271 特殊遷移可能か)<br/>
    /// Bit 8: CanSpecialTransition2 (state machine 298 特殊遷移２可能か)<br/>
    /// Bit 21: EndedByDexterityCancel (state machine 313 技量キャンセルでアニメ終了したか)<br/>
    /// </summary>
    [FieldOffset(0x8C)]
    public uint Flags_8C;
    public readonly bool CanSpecialTransition => (Flags_8C >> 7 & 1) != 0;
    public readonly bool CanSpecialTransition2 => (Flags_8C >> 8 & 1) != 0;
    public readonly bool EndedByDexterityCancel => (Flags_8C >> 21 & 1) != 0;

    [FieldOffset(0x1F4)]
    public float Unk_1F4;

    /// <summary>Bit 2: BowStance (state machine 226 弓構え中か)</summary>
    [FieldOffset(0x250)]
    public uint Flags_250;
    public readonly bool BowStance => (Flags_250 >> 2 & 1) != 0;

    [FieldOffset(0x254)]
    [Source("state machine 249 右手魔法か")]
    public uint RightHandMagic;

    [FieldOffset(0x258)]
    [Source("state machine 267 はしごアクション状態取得")]
    public sbyte LadderState;

    [FieldOffset(0x260)]
    [Source("state machine 209 装備切替可能な状態か")]
    public byte CanSwapEquipment;

    /// <summary>Bit 0: CatLanding (state machine 246 猫の着地有効か)</summary>
    [FieldOffset(0x35C)]
    public byte Flags_35C;
    public readonly bool CatLanding => (Flags_35C >> 0 & 1) != 0;

    [FieldOffset(0x51C)]
    [Source("state machine 293 はしごの手状態を取得")]
    public byte LadderHandState;

    /// <summary>Bit 0: FloorSlide (state machine 296 床滑り降り)</summary>
    [FieldOffset(0x524)]
    public byte Flags_524;
    public readonly bool FloorSlide => (Flags_524 >> 0 & 1) != 0;
}
