using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrActionRequestModule. What the player's input or the AI asks the character to do, and what the current animation lets it do</summary>
[GameClass("CS::CSChrActionRequestModule", Vtable = 0x2C0C808, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSChrActionRequestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Actions asked for now, one bit for each action ID (the button is held, or the AI asks).</summary>
    [FieldOffset(0x10)]
    [Source("function 3E9A30 builds the new and released requests from it; 3E9830 sets a bit")]
    public ulong Requests;

    /// <summary>The requests of the frame before.</summary>
    [FieldOffset(0x18)]
    [Source("function 3E9A30 compares it with Requests")]
    public ulong PreviousRequests;

    /// <summary>Actions asked for in this frame and not in the one before.</summary>
    [FieldOffset(0x20)]
    [Source("function 3E9A30: set in Requests, not in PreviousRequests")]
    public ulong NewRequests;

    /// <summary>Actions no longer asked for.</summary>
    [FieldOffset(0x28)]
    [Source("function 3E9A30: set in PreviousRequests, not in Requests")]
    public ulong ReleasedRequests;

    /// <summary>Requests that may start now, which the behaviour script reacts to.</summary>
    [FieldOffset(0x30)]
    [Source("function 3E9A30 fills it from QueuedRequests and CancelableActions; env 1106 ActionRequest answers from it")]
    public ulong AcceptedRequests;

    /// <summary>Requests remembered until the animation lets them start.</summary>
    [FieldOffset(0x38)]
    [Source("function 3E9A30 keeps a new request here while QueueableActions allows it")]
    public ulong QueuedRequests;

    /// <summary>Actions whose input is ignored.</summary>
    [FieldOffset(0x40)]
    [Source("function 3E9A30 removes these bits from Requests; 3E9970 sets one, 3E99A0 all")]
    public ulong DisabledRequests;

    /// <summary>Attack actions 0 to 3 whose input is held, also while the input stands for another action (such as a dual attack).</summary>
    [FieldOffset(0x48)]
    [Source("functions 3A6680 and 3B6FC0 set the bit of an attack through 3E9820 even when they put another action into Requests for it")]
    public ulong AttackInputs;

    [FieldOffset(0x50)]
    public CSChrActionRequestModule* Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x98)]
    public uint Unk_98;

    /// <summary>Actions whose input is remembered during this part of the animation.</summary>
    [FieldOffset(0xA0)]
    [Source("time act event handlers 416E90 to 417060 set the bits through 3E9930, 3E9A30 clears them each frame")]
    public ulong QueueableActions;

    /// <summary>Actions that may interrupt this part of the animation.</summary>
    [FieldOffset(0xA8)]
    [Source("time act code 40D390 sets the bits through 3E98A0, 3E9A30 clears them each frame")]
    public ulong CancelableActions;

    /// <summary>QueueableActions of the last update.</summary>
    [FieldOffset(0xB0)]
    [Source("function 3E9A30 copies QueueableActions before it clears them; 3E96B0 tests it")]
    public ulong LastQueueableActions;

    /// <summary>How long each of the first 18 actions has been asked for, in seconds.</summary>
    [FieldOffset(0xB8)]
    [Source("function 3E9A30 adds the frame time while the request's bit is set, else 0")]
    public fixed float RequestHoldTimes[18];

    /// <summary>How long the input of each of the four attack actions has been held, in seconds.</summary>
    [FieldOffset(0x100)]
    [Source("function 3E9A30 adds the frame time while the bit of AttackInputs is set, else 0")]
    public fixed float AttackInputHoldTimes[4];

    [FieldOffset(0x110)]
    [Source("state machine 1111 移動リクエスト継続時間")]
    public float MoveRequestDuration;

    [FieldOffset(0x114)]
    [Source("state machine 106 AI行動タイプを取得")]
    public uint AiActionType;

    [FieldOffset(0x118)]
    [Source("state machine 1104 ジェスチャーIDを取得")]
    public uint GestureId;

    /// <summary>
    /// Bit 0: HasMoveRequest. The character is asked to move (state machine 1110 MovementRequest)<br/>
    /// Bit 1: HadMoveRequest. HasMoveRequest of the last update (function 3E9A30 copies HasMoveRequest into it at the end of the update)<br/>
    /// </summary>
    [FieldOffset(0x11C)]
    public byte Flags_11C;
    public readonly bool HasMoveRequest => (Flags_11C >> 0 & 1) != 0;
    public readonly bool HadMoveRequest => (Flags_11C >> 1 & 1) != 0;

    /// <summary>
    /// Bit 0: IsInputQueueResetRequested. Forgets the queued requests at the next update (behaviour script act 9101 ResetInputQueue)<br/>
    /// Bit 3: IsAnimCancelPossible. The animation can be interrupted by any action (behaviour script env 300 IsGeneralAnimCancelPossible)<br/>
    /// Bit 4: IsAiChainActionPossible. The AI may start its next action in a chain (behaviour script env 107 GetAIChainActionType)<br/>
    /// Bit 5: IsAiAttackCancelPossible. The AI may interrupt the animation with an attack (behaviour script env 120 GetAIAtkCancelType; time act event 0 type 86)<br/>
    /// Bit 6: IsAiChainStepPossible. The AI may interrupt the animation with a step (behaviour script env 118 GetAIChainStepType)<br/>
    /// Bit 7: IsAiEndureCancelPossible. The AI may interrupt the animation to endure an attack (behaviour script env 123 GetAIEndureCancelType; time act event 0 type 122)<br/>
    /// Bit 8: IsAiBackstabCancelPossible. The AI may interrupt the animation to answer a backstab (behaviour script env 124 GetAIVersusBackstabCancelType; time act event 0 type 123)<br/>
    /// Bit 11: IsCancelDisabled. No action may interrupt the animation (every cancel check returns false while it is set)<br/>
    /// </summary>
    [FieldOffset(0x120)]
    public ushort Flags_120;
    public readonly bool IsInputQueueResetRequested => (Flags_120 >> 0 & 1) != 0;
    public readonly bool IsAnimCancelPossible => (Flags_120 >> 3 & 1) != 0;
    public readonly bool IsAiChainActionPossible => (Flags_120 >> 4 & 1) != 0;
    public readonly bool IsAiAttackCancelPossible => (Flags_120 >> 5 & 1) != 0;
    public readonly bool IsAiChainStepPossible => (Flags_120 >> 6 & 1) != 0;
    public readonly bool IsAiEndureCancelPossible => (Flags_120 >> 7 & 1) != 0;
    public readonly bool IsAiBackstabCancelPossible => (Flags_120 >> 8 & 1) != 0;
    public readonly bool IsCancelDisabled => (Flags_120 >> 11 & 1) != 0;

    /// <summary>NewRequests of the last update, kept for display.</summary>
    [FieldOffset(0x128)]
    [Source("function 3E9A30 copies NewRequests at the end of the update; nothing reads it")]
    public ulong LastNewRequests;

    /// <summary>AcceptedRequests of the last update, kept for display.</summary>
    [FieldOffset(0x130)]
    [Source("function 3E9A30 copies AcceptedRequests at the end of the update; nothing reads it")]
    public ulong LastAcceptedRequests;

    /// <summary>QueuedRequests of the last update, kept for display.</summary>
    [FieldOffset(0x138)]
    [Source("function 3E9A30 copies QueuedRequests at the end of the update; nothing reads it")]
    public ulong LastQueuedRequests;

    /// <summary>CancelableActions of the last update, kept for display.</summary>
    [FieldOffset(0x148)]
    [Source("function 3E9A30 copies CancelableActions before it clears them; nothing reads it")]
    public ulong LastCancelableActions;

    /// <summary>AiActionType of the last update, kept for display.</summary>
    [FieldOffset(0x150)]
    [Source("function 3E9A30 copies AiActionType at the end of the update; nothing reads it")]
    public int LastAiActionType;

    [FieldOffset(0x158)]
    public byte Unk_158;
}
