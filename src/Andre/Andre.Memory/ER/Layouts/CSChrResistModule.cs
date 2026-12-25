using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrResistModule. Build-up of poison, scarlet rot, blood loss, death blight, frostbite, sleep and madness, in this order in every array</summary>
[GameClass("CS::CSChrResistModule", Vtable = 0x2A3B1E0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSChrResistModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What is left before the ailment starts.</summary>
    [FieldOffset(0x10)]
    [Source("function 43E0E0 lowers it, the ailment starts at 0")]
    public fixed int Resist[7];

    /// <summary>Full resistance, to which Resist refills.</summary>
    [FieldOffset(0x2C)]
    [Source("update 43EB20: base resistance times the rate plus the points")]
    public fixed int MaxResist[7];

    /// <summary>Recovery not yet added to Resist.</summary>
    [FieldOffset(0x48)]
    [Source("function 43EA30 keeps the part of the recovery below 1 here")]
    public fixed float RecoverRemainder[7];

    /// <summary>How often each ailment has started, at most 5; it picks the ResistCorrectParam step.</summary>
    [FieldOffset(0x64)]
    [Source("build-up code 43DE90 counts to 5")]
    public fixed int TriggerCounts[7];

    /// <summary>Points added to the full resistance for the ailments already suffered.</summary>
    [FieldOffset(0x80)]
    [Source("ResistCorrectParam.addPoint1 to addPoint5, added in update 43EB20")]
    public fixed float CorrectPoints[7];

    /// <summary>Multiplier on the full resistance for the ailments already suffered.</summary>
    [FieldOffset(0x9C)]
    [Source("ResistCorrectParam.addRate1 to addRate5, multiplied in update 43EB20")]
    public fixed float CorrectRates[7];

    /// <summary>One bit for each ailment that has started.</summary>
    [FieldOffset(0xB8)]
    [Source("state machine 409 IsStatusEffectTriggered")]
    public uint TriggeredFlags;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xBC)]
    public byte Unk_BC;
}
