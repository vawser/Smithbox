using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrActionRequestModule. What the player's input or the AI asks the character to do, and what the current animation lets it do. An action has the number group * 1000 + bit; every set of actions has one word for each of the 5 groups.</summary>
[GameClass("CS::CSChrActionRequestModule", Vtable = 0x37EA940, Size = 0x335D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x335D0)]
public unsafe struct CSChrActionRequestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Actions asked for now, one bit for each action (the button is held, or the AI asks).</summary>
    [FieldOffset(0x10)]
    [Source("765A60 sets the bit of an action, 766730 builds the new and released requests from it")]
    public fixed ulong Requests[5];

    /// <summary>The requests of the frame before.</summary>
    [FieldOffset(0x38)]
    [Source("7673D0 copies Requests here and clears them; 766730 compares the two")]
    public fixed ulong PreviousRequests[5];

    /// <summary>Actions asked for in this frame and not in the one before.</summary>
    [FieldOffset(0x60)]
    [Source("766730: set in Requests, not in PreviousRequests; 764B50 tests it")]
    public fixed ulong NewRequests[5];

    /// <summary>Actions no longer asked for.</summary>
    [FieldOffset(0x88)]
    [Source("766730: set in PreviousRequests, not in Requests; 7652B0 tests it")]
    public fixed ulong ReleasedRequests[5];

    /// <summary>New requests remembered until the animation lets them start.</summary>
    [FieldOffset(0x5B0)]
    [Source("766880 sets the bit with a time from TentativePlayerParam.precedeInput_InputTimeSec while the action can't start yet")]
    public fixed ulong QueuedRequests[5];

    /// <summary>Released actions remembered until the animation lets them take effect.</summary>
    [FieldOffset(0xAB0)]
    [Source("766880 sets the bit when 767CF0 finds the action released, with the same time limit")]
    public fixed ulong QueuedReleases[5];

    /// <summary>Requests that may start now.</summary>
    [FieldOffset(0xFB0)]
    [Source("766880 sets the bits of queued requests that may start; 764230 answers from it")]
    public fixed ulong AcceptedRequests[5];

    /// <summary>Released actions that take effect now.</summary>
    [FieldOffset(0xFD8)]
    [Source("766880 sets the bits of queued releases that may take effect now")]
    public fixed ulong AcceptedReleases[5];

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33450; set to 0.</summary>
    [FieldOffset(0x33448)]
    public ulong Unk_33448;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33470; set to the result of 768C50; compared with CS::CSChrActionRequestModule+33470.</summary>
    [FieldOffset(0x33468)]
    public ulong Unk_33468;

    /// <summary>Not named yet. Seen: set to the result of 768C50; compared with CS::CSChrActionRequestModule+33468; compared with a calculation with CS::CSChrActionRequestModule+33468.</summary>
    [FieldOffset(0x33470)]
    public ulong Unk_33470;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33490; set to 0.</summary>
    [FieldOffset(0x33488)]
    public ulong Unk_33488;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+334B0; is an index into a table; used in sub with CS::CSChrActionRequestModule+334B0.</summary>
    [FieldOffset(0x334A8)]
    public ulong Unk_334A8;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+334D0; set to 0.</summary>
    [FieldOffset(0x334C8)]
    public ulong Unk_334C8;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+334F0; is an index into a table; compared with CS::CSChrActionRequestModule+334F0.</summary>
    [FieldOffset(0x334E8)]
    public ulong Unk_334E8;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33510; set to 0.</summary>
    [FieldOffset(0x33508)]
    public ulong Unk_33508;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33530; returned by 762500; returned by 763070.</summary>
    [FieldOffset(0x33528)]
    public ulong Unk_33528;

    /// <summary>Slot whose animation the time act events belong to at the moment.</summary>
    [FieldOffset(0x33544)]
    [Source("789E80 stores the slot of the animation around its time act events, 763DB0 returns it")]
    public int CurrentSlot;

    /// <summary>Actions that may interrupt this part of the animation.</summary>
    [FieldOffset(0x33548)]
    [Source("time act event 0 sets the bits through 765CD0, 766880 accepts a queued request while its bit is set")]
    public fixed ulong CancelableActions[5];

    /// <summary>One bit for each weapon slot the animation names in this frame.</summary>
    [FieldOffset(0x33570)]
    [Source("inferred: time act event 38 sets the bit of a weapon slot through 7663B0, 765290 tests it")]
    public uint EnabledWeaponSlots;

    /// <summary>How long each action has been asked for, in seconds; one value for each action number.</summary>
    [FieldOffset(0x33580)]
    [Source("766880 adds the frame time while the request's bit is set, else 0")]
    public nint RequestHoldTimes;

    /// <summary>RequestHoldTimes of the frame before.</summary>
    [FieldOffset(0x33588)]
    [Source("766880 copies RequestHoldTimes here before it counts on")]
    public nint LastRequestHoldTimes;

    /// <summary>How long the character has been asked to move, in seconds.</summary>
    [FieldOffset(0x33590)]
    [Source("766880 adds the frame time while HasMoveRequest is set, else 0")]
    public float MoveRequestTime;

    /// <summary>Bit 0: HasMoveRequest. The character is asked to move (inferred: 766880 counts MoveRequestTime while it is set, 7673D0 clears it each frame)</summary>
    [FieldOffset(0x335C0)]
    public byte Flags_335C0;
    public readonly bool HasMoveRequest => (Flags_335C0 >> 0 & 1) != 0;
}
