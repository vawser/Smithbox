using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNecroBuddyManImpl+8 points to at 0x10. It has no vtable, so the game doesn't tell its name. One family spirit of the Revenant.</summary>
[GameClass("CS::CSNecroBuddyManImpl+8+10", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct NecroBuddySlot
{
    /// <summary>Handle of the character of the spirit.</summary>
    [FieldOffset(0x0)]
    [Source("3861A0 stores the handle of the character it made")]
    public ulong SpiritHandle;

    /// <summary>0 not summoned, 10 is appearing, 11 active, 20 is leaving, 22 is leaving to be summoned again, 99 died.</summary>
    [FieldOffset(0x8)]
    [Source("3874F0, 3895E0 and 3897C0 switch on it")]
    public byte State;

    /// <summary>BuddyParam row of the spirit.</summary>
    [FieldOffset(0xC)]
    [Source("3861A0 stores the row it made the spirit from")]
    public int BuddyParamId;

    /// <summary>Special effect that raises the power of the spirit.</summary>
    [FieldOffset(0x10)]
    [Source("3874F0 adds a number of the player to BuddyParam.baseDopingSpEffectId and applies the result when it changed")]
    public int DopingSpEffectId;

    /// <summary>The spirit is to appear at SummonPosition.</summary>
    [FieldOffset(0x14)]
    [Source("386D20 and 3895E0 set it, 3897C0 starts the appearance and clears it")]
    public bool IsSummonStarting;

    /// <summary>Place where the spirit appears.</summary>
    [FieldOffset(0x20)]
    [Source("386D20 works it out from the owner with BuddyParam.x_offset and z_offset, 3897C0 puts the spirit there")]
    public Vector4 SummonPosition;

    /// <summary>Direction of the owner at the summoning, in radians.</summary>
    [FieldOffset(0x30)]
    [Source("inferred: 3897C0 adds BuddyParam.y_angle to it for the direction of the spirit")]
    public float SummonAngle;

    /// <summary>Packed map ID of the summoning place that was sent to the other players.</summary>
    [FieldOffset(0x34)]
    [Source("3897C0 stores the map it sent to the other players")]
    public int SentMapId;

    /// <summary>Position of the summoning place in SentMapId.</summary>
    [FieldOffset(0x38)]
    [Source("3897C0 stores the position it sent to the other players")]
    public Vector3 SentMapPosition;

    /// <summary>Packed map ID of the summoning place received from the owner.</summary>
    [FieldOffset(0x44)]
    [Source("386800 and 386B20 store it from the message of the owner")]
    public int ReceivedMapId;

    /// <summary>Position of the summoning place in ReceivedMapId.</summary>
    [FieldOffset(0x48)]
    [Source("386800 and 386B20 store it from the message of the owner")]
    public Vector3 ReceivedMapPosition;

    /// <summary>
    /// Bit 0: IsLeaveRequested. The spirit is to leave (3874F0 sets it when the spirit is farther away than PlayerCommonParam.revenantDesummonDistance or the owner died, then sets State 20)<br/>
    /// Bit 1: IsRepeatRequested. The active spirit is to leave and appear again (386D20 sets it when an active spirit is summoned; 3895E0 makes it leave first)<br/>
    /// Bit 2: IsRepeatPending. The spirit appears again as soon as it has left (3895E0 sets it with State 22 and starts the summoning once State is 0)<br/>
    /// Bit 4: IsPlaced. The spirit stands at the summoning place; false while the map there is not loaded (386800, 386B20 and 3897C0 set it after they put the spirit at its place)<br/>
    /// </summary>
    [FieldOffset(0x54)]
    public byte Flags_54;
    public readonly bool IsLeaveRequested => (Flags_54 >> 0 & 1) != 0;
    public readonly bool IsRepeatRequested => (Flags_54 >> 1 & 1) != 0;
    public readonly bool IsRepeatPending => (Flags_54 >> 2 & 1) != 0;
    public readonly bool IsPlaced => (Flags_54 >> 4 & 1) != 0;
}
