using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrActionRequestModule. What the player's input or the AI asks the character to do, and what the current animation lets it do</summary>
[GameClass("CS::CSChrActionRequestModule", Vtable = 0x2A34790, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSChrActionRequestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Actions asked for now, one bit for each action ID (the button is held, or the AI asks).</summary>
    [FieldOffset(0x10)]
    [Source("function 408220 builds the new and released requests from it")]
    public ulong Requests;

    /// <summary>The requests of the frame before.</summary>
    [FieldOffset(0x18)]
    [Source("function 408220 compares it with Requests")]
    public ulong PreviousRequests;

    /// <summary>Actions asked for in this frame and not in the one before.</summary>
    [FieldOffset(0x20)]
    [Source("function 408220: set in Requests, not in PreviousRequests")]
    public ulong NewRequests;

    /// <summary>Actions no longer asked for.</summary>
    [FieldOffset(0x28)]
    [Source("function 408220: set in PreviousRequests, not in Requests")]
    public ulong ReleasedRequests;

    /// <summary>Requests that may start now, which the behaviour script reacts to.</summary>
    [FieldOffset(0x30)]
    [Source("function 408220 fills it from QueuedRequests and CancelableActions; state machine reads it")]
    public ulong AcceptedRequests;

    /// <summary>Requests remembered until the animation lets them start.</summary>
    [FieldOffset(0x38)]
    [Source("function 408220 keeps a new request here while QueueableActions allows it")]
    public ulong QueuedRequests;

    /// <summary>Actions whose input is ignored.</summary>
    [FieldOffset(0x40)]
    [Source("function 408220 removes these bits from Requests")]
    public ulong DisabledRequests;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Actions whose input is remembered during this part of the animation.</summary>
    [FieldOffset(0x98)]
    [Source("time act event 0 sets the bits, 408220 clears them each frame")]
    public ulong QueueableActions;

    /// <summary>Actions that may interrupt this part of the animation.</summary>
    [FieldOffset(0xA0)]
    [Source("time act event 0 sets the bits, 408220 clears them each frame")]
    public ulong CancelableActions;

    /// <summary>QueueableActions of the last update.</summary>
    [FieldOffset(0xA8)]
    [Source("function 408220 copies QueueableActions before it clears them")]
    public ulong LastQueueableActions;

    /// <summary>How long each of the first 16 actions has been asked for, in seconds.</summary>
    [FieldOffset(0xB0)]
    [Source("function 408220 adds the frame time while the request's bit is set, else 0")]
    public fixed float RequestHoldTimes[16];

    [FieldOffset(0xF0)]
    [Source("state machine 1111 移動リクエスト継続時間")]
    public float MoveRequestDuration;

    [FieldOffset(0xF4)]
    [Source("state machine 106 AI行動タイプを取得")]
    public uint AiActionType;

    [FieldOffset(0xF8)]
    [Source("state machine 1104 ジェスチャーIDを取得")]
    public uint GestureId;

    /// <summary>Bit 0: HasMoveRequest. The character is asked to move (state machine 1110 MovementRequest)</summary>
    [FieldOffset(0xFC)]
    public byte Flags_FC;
    public readonly bool HasMoveRequest => (Flags_FC >> 0 & 1) != 0;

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
    [FieldOffset(0x100)]
    public ushort Flags_100;
    public readonly bool IsInputQueueResetRequested => (Flags_100 >> 0 & 1) != 0;
    public readonly bool IsAnimCancelPossible => (Flags_100 >> 3 & 1) != 0;
    public readonly bool IsAiChainActionPossible => (Flags_100 >> 4 & 1) != 0;
    public readonly bool IsAiAttackCancelPossible => (Flags_100 >> 5 & 1) != 0;
    public readonly bool IsAiChainStepPossible => (Flags_100 >> 6 & 1) != 0;
    public readonly bool IsAiEndureCancelPossible => (Flags_100 >> 7 & 1) != 0;
    public readonly bool IsAiBackstabCancelPossible => (Flags_100 >> 8 & 1) != 0;
    public readonly bool IsCancelDisabled => (Flags_100 >> 11 & 1) != 0;
}
