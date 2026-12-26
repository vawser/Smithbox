using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrActionRequestModule. What the player's input or the AI asks the character to do, and what the current animation lets it do. Every bit is one action.</summary>
[GameClass("NS_SPRJ::SprjChrActionRequestModule", Vtable = 0x2A729D8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct SprjChrActionRequestModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Actions asked for now.</summary>
    [FieldOffset(0x10)]
    [Source("B2BC50 sets and clears the bits for the pad and AI manipulators")]
    public ulong Requests;

    /// <summary>The requests of the update before.</summary>
    [FieldOffset(0x18)]
    [Source("B2C190 compares it with Requests")]
    public ulong PreviousRequests;

    /// <summary>Requests that began in this update.</summary>
    [FieldOffset(0x20)]
    [Source("B2C190: in Requests but not in PreviousRequests")]
    public ulong StartedRequests;

    /// <summary>Requests that ended in this update.</summary>
    [FieldOffset(0x28)]
    [Source("B2C190: in PreviousRequests but not in Requests")]
    public ulong EndedRequests;

    /// <summary>Actions the animation lets start now.</summary>
    [FieldOffset(0x30)]
    [Source("B2C190 moves queued requests here once CancelableActions has them; HKS env 1106 ActionRequest reads it (B2B6D0)")]
    public ulong AcceptedRequests;

    /// <summary>Actions remembered until the animation lets them start.</summary>
    [FieldOffset(0x38)]
    [Source("B2C190 adds the started requests that are in QueueableActions; B2AFD0 has them forgotten")]
    public ulong QueuedRequests;

    /// <summary>The module itself, for the part that keeps the actions of each slot.</summary>
    [FieldOffset(0x40)]
    [Source("B2B760 reads StartedRequests of the module through it")]
    public SprjChrActionRequestModule* SlotOwner;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionRequestModule+58; compared with NS_SPRJ::SprjChrActionRequestModule+58; points to an object: reads its +0 (UInt32).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionRequestModule+78; compared with NS_SPRJ::SprjChrActionRequestModule+78; is an index into a table.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionRequestModule+98; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionRequestModule+B8; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Slot the current time act event belongs to.</summary>
    [FieldOffset(0xC8)]
    [Source("B2BC90 and B2BE30 file the actions under it")]
    public int CurrentSlot;

    /// <summary>Actions whose input is remembered during this part of the animation.</summary>
    [FieldOffset(0xD0)]
    [Source("time act event 0 sets the bits (B2BE00), B2C190 clears them each update")]
    public ulong QueueableActions;

    /// <summary>QueueableActions of the update before.</summary>
    [FieldOffset(0xD8)]
    [Source("B2C190 copies QueueableActions into it")]
    public ulong PreviousQueueableActions;

    /// <summary>Actions that may interrupt this part of the animation.</summary>
    [FieldOffset(0xE0)]
    [Source("time act event 0 sets the bits (B2BDC0), B2C190 clears them each update")]
    public ulong CancelableActions;

    /// <summary>How long each action has been asked for, in seconds.</summary>
    [FieldOffset(0xE8)]
    [Source("B2C190 adds the update time to the entry of each action asked for, else sets 0")]
    public fixed float RequestTimes[33];

    /// <summary>How long the character has been asked to move, in seconds.</summary>
    [FieldOffset(0x16C)]
    [Source("B2C190 adds the update time while HasMoveRequest is set; HKS env 1111")]
    public float MoveRequestTime;

    /// <summary>
    /// Bit 0: HasMoveRequest. The character is asked to move (B2BF40 sets it; HKS env 1110 MovementRequest (B2BAC0))<br/>
    /// Bit 1: IsMoveAccepted. The animation lets the movement start (B2C190 sets it when HasMoveRequest and IsMoveCancelPossible are set; HKS env 1110 reads it)<br/>
    /// </summary>
    [FieldOffset(0x184)]
    public byte Flags_184;
    public readonly bool HasMoveRequest => (Flags_184 >> 0 & 1) != 0;
    public readonly bool IsMoveAccepted => (Flags_184 >> 1 & 1) != 0;

    /// <summary>
    /// Bit 0: IsQueueResetRequested. Forgets the queued requests at the next update (HKS act 9101 ResetInputQueue (B2AFD0))<br/>
    /// Bit 1: IsMoveCancelPossible. Moving may interrupt this part of the animation (time act event 0 sets it (B2BF10); B2C190 clears it)<br/>
    /// </summary>
    [FieldOffset(0x188)]
    public byte Flags_188;
    public readonly bool IsQueueResetRequested => (Flags_188 >> 0 & 1) != 0;
    public readonly bool IsMoveCancelPossible => (Flags_188 >> 1 & 1) != 0;

    /// <summary>StartedRequests as the last update left it.</summary>
    [FieldOffset(0x190)]
    [Source("B2C190 copies StartedRequests at its end")]
    public ulong LastStartedRequests;

    /// <summary>AcceptedRequests as the last update left it.</summary>
    [FieldOffset(0x198)]
    [Source("B2C190 copies AcceptedRequests at its end")]
    public ulong LastAcceptedRequests;

    /// <summary>QueuedRequests as the last update left it.</summary>
    [FieldOffset(0x1A0)]
    [Source("B2C190 copies QueuedRequests at its end")]
    public ulong LastQueuedRequests;

    /// <summary>QueueableActions as the last update found it.</summary>
    [FieldOffset(0x1A8)]
    [Source("B2C190 copies QueueableActions before it clears it")]
    public ulong LastQueueableActions;

    /// <summary>CancelableActions as the last update found it.</summary>
    [FieldOffset(0x1B0)]
    [Source("B2C190 copies CancelableActions before it clears it")]
    public ulong LastCancelableActions;

    /// <summary>Requests are accepted for each slot on its own.</summary>
    [FieldOffset(0x1B8)]
    [Source("B2BDC0, B2B6D0 and B2B8C0 use the slot lists while it is set")]
    public bool KeepsSlotActions;
}
