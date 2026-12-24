using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrHookshotModule. The claw shot of one character: where it aims, what it hit, and the approach to the target.</summary>
[GameClass("CS::CSChrHookshotModule", Vtable = 0x2C123E8, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct CSChrHookshotModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Handle of the character that hit this one with a claw shot in this update, -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("447440 stores the handle of the character that hit with the claw shot, 3E2020 resets it at every update")]
    public ulong AttackerHandle;

    [FieldOffset(0x18)]
    [Source("state machine 413 フックショット攻撃者との距離を取得")]
    public float HookshotAttackerDistance;

    /// <summary>What the claw shot would hit now.</summary>
    [FieldOffset(0x20)]
    [Source("4456F0 fills it from a ray along the aim direction; 447F60 clears it at every update")]
    public HookshotTarget AimTarget;

    /// <summary>What the claw shot has hit and is pulling to.</summary>
    [FieldOffset(0x70)]
    [Source("448000 fills it when the claw shot connects; 447D70 moves towards it, 447A20 clears it")]
    public HookshotTarget HitTarget;

    /// <summary>Handle of the effect that marks the place the claw shot would hit.</summary>
    [FieldOffset(0xC0)]
    [Source("447B60 creates SFX 460050 or 460051 here and moves it to the aim position")]
    public nint AimMarkerSfx;

    /// <summary>The aim marker is the one for a valid target (SFX 460050), otherwise the one for no target (460051).</summary>
    [FieldOffset(0xC8)]
    [Source("447B60 compares it with AimTarget and makes the effect again when it differs")]
    public bool IsAimMarkerOnTarget;

    [FieldOffset(0xC9)]
    [Source("state machine 411 フックショット接近を中断するか")]
    public byte CancelHookshotApproach;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0xCB)]
    [Source("state machine 412 フックショット攻撃のヒット対象を取得")]
    public byte HookshotHitTarget;

    /// <summary>Drops HitTarget at the next update.</summary>
    [FieldOffset(0xCC)]
    [Source("447A20 clears HitTarget with it, then resets it")]
    public bool ClearHitTargetRequest;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Distance in metres from the target at which the approach ends.</summary>
    [FieldOffset(0xF4)]
    [Source("447D70 ends the approach when the target is nearer than it; constructor sets 2")]
    public float ApproachStopDistance;

    /// <summary>Handle of the last character that hit this one with a claw shot, -1 for none.</summary>
    [FieldOffset(0xF8)]
    [Source("447440 stores the same handle as AttackerHandle; nothing resets it")]
    public ulong LastAttackerHandle;

    /// <summary>Distance in metres to the last claw shot attacker at the hit, -1 for none.</summary>
    [FieldOffset(0x100)]
    [Source("447440 stores the same distance as at 18; nothing resets it")]
    public float LastAttackerDistance;

    [FieldOffset(0x109)]
    public byte Unk_109;

    [FieldOffset(0x10A)]
    public byte Unk_10A;

    [FieldOffset(0x10E)]
    public byte Unk_10E;
}
