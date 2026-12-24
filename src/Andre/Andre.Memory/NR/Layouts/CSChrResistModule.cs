using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrResistModule. Build-up of poison, scarlet rot, blood loss, death blight, frostbite, sleep and madness, in this order in every array</summary>
[GameClass("CS::CSChrResistModule", Vtable = 0x2C113C8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSChrResistModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What is left before the ailment starts.</summary>
    [FieldOffset(0x10)]
    [Source("same use as in ER, function 42DEF0")]
    public fixed int Resist[7];

    /// <summary>Full resistance, to which Resist refills.</summary>
    [FieldOffset(0x2C)]
    [Source("update 42E010: base resistance times CorrectRates plus CorrectPoints")]
    public fixed int MaxResist[7];

    /// <summary>Recovery below 1 that isn't added to Resist yet.</summary>
    [FieldOffset(0x48)]
    [Source("function 42DEF0 adds the whole part to Resist and keeps the rest here")]
    public fixed float RecoverRemainder[7];

    /// <summary>How often each ailment has started; it picks the ResistCorrectParam step.</summary>
    [FieldOffset(0x64)]
    [Source("build-up code 42CD70 adds 1 at [this+64+index*4] and stops at the number E82990 returns")]
    public fixed int TriggerCounts[7];

    /// <summary>Points added to the full resistance for the ailments already suffered.</summary>
    [FieldOffset(0x80)]
    [Source("update 42E010 adds them to the base resistance times CorrectRates")]
    public fixed float CorrectPoints[7];

    /// <summary>Multiplier on the full resistance for the ailments already suffered.</summary>
    [FieldOffset(0x9C)]
    [Source("ResistCorrectParam.addRate1 to addRate5, multiplied in update 42E010")]
    public fixed float CorrectRates[7];

    /// <summary>One bit for each ailment that has started.</summary>
    [FieldOffset(0xB8)]
    [Source("state machine 409 IsStatusEffectTriggered")]
    public uint TriggeredFlags;
}
