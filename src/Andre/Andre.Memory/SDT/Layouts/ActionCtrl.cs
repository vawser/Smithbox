using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ActionCtrl</summary>
[GameClass("NS_SPRJ::ActionCtrl", Vtable = 0x29D1148, Size = 0x5B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5B8)]
public unsafe struct ActionCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Control of the character that acts.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 7D6A90 stores its argument")]
    public ChrCtrl* ChrCtrl;

    /// <summary>Bit 10: IsAnimCancelPossible. Another animation may interrupt the current one (HKS env 300 IsGeneralAnimCancelPossible)</summary>
    [FieldOffset(0x88)]
    public ushort Flags_88;
    public readonly bool IsAnimCancelPossible => (Flags_88 >> 10 & 1) != 0;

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

    /// <summary>Bit 0: IsDead. The character has died (9FA0C0 sets it at death and 9EAC30 clears it when the character comes back; 9E5C00 returns it through ChrSetEntry, and debug text 9FAD10 prints that as "Dead Flag")</summary>
    [FieldOffset(0x9C)]
    public byte Flags_9C;
    public readonly bool IsDead => (Flags_9C >> 0 & 1) != 0;

    /// <summary>Share of the animation's movement that is taken away.</summary>
    [FieldOffset(0x1F4)]
    [Source("time act event B57D60 stores it and sets bit 1 at 8C; 7E1820 then multiplies ChrCtrl.RootMotionMove by 1 minus it (0 to 1)")]
    public float RootMotionReduction;

    /// <summary>
    /// Bit 0: IsAiChainActionPossible. The AI may go on with its next action (HKS env 107 GetAIChainActionType needs it and one more condition; time act event 0 sets it (B51B70); 7D8CE0 clears it)<br/>
    /// Bit 1: IsAiChainStepPossible. The AI may go on with a step (HKS env 118 GetAIChainStepType; time act event 0 sets it (B51B70))<br/>
    /// Bit 2: IsAiAttackCancelPossible. The AI may break off its attack (HKS env 120 GetAIAtkCancelType; time act event 0 sets it (B51B70))<br/>
    /// Bit 3: IsAiEndureCancelPossible. The AI may break off its action to endure a hit (HKS env 123 GetAIEndureCancelType; time act event 0 sets it (B51B70))<br/>
    /// Bit 4: IsAiBackstabCancelPossible. The AI may break off its action against a backstab (HKS env 124 GetAIVersusBackstabCancelType; time act event 0 sets it (B51B70))<br/>
    /// </summary>
    [FieldOffset(0x1F8)]
    public byte Flags_1F8;
    public readonly bool IsAiChainActionPossible => (Flags_1F8 >> 0 & 1) != 0;
    public readonly bool IsAiChainStepPossible => (Flags_1F8 >> 1 & 1) != 0;
    public readonly bool IsAiAttackCancelPossible => (Flags_1F8 >> 2 & 1) != 0;
    public readonly bool IsAiEndureCancelPossible => (Flags_1F8 >> 3 & 1) != 0;
    public readonly bool IsAiBackstabCancelPossible => (Flags_1F8 >> 4 & 1) != 0;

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
