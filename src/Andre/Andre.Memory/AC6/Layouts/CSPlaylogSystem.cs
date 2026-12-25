using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPlaylogSystemImp</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x3B533C8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator used for the play logs.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 170EA90; 1710410 passes it to the play log it builds")]
    public nint Allocator;

    /// <summary>True when play logs are collected.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 170EA90 copies it from its argument; tested before every play log is written (17141C0, 1714320, 170F5D0)")]
    public bool IsEnabled;

    /// <summary>Has play logs written even when IsEnabled is off. Nothing in the game sets it.</summary>
    [FieldOffset(0x11)]
    [Source("inferred: 170F5D0 and every function that writes a play log go on when IsEnabled or this is set; the constructor 170EA90 clears it and nothing else writes it")]
    public bool IsForceEnabled;

    /// <summary>Value of the setting that has the logs written locally.</summary>
    [FieldOffset(0x12)]
    [Source("constructor 170EA90 reads the setting Debug.Report.Funnel.OutputLocal; 17103A0 hands the logs to 32612B0 instead of 32612C0 when it is set")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x13)]
    [Source("1710410 sets it after the first detailed log; constructor 170EA90 calls that when Debug.Report.Funnel.SeriousPlaylog is set")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    [Source("constructor 170EA90, first member of the string at 20")]
    public nint PlaylogIdAllocator;

    /// <summary>ID that all logs of the run share; holds a pointer to the text when PlaylogIdCapacity is above 7.</summary>
    [FieldOffset(0x20)]
    [Source("170FC10 builds it from the date and time; constructor 170EA90 prints it as \"PlaylogId\"")]
    public fixed char PlaylogId[8];

    /// <summary>Number of letters.</summary>
    [FieldOffset(0x30)]
    [Source("length of the string at PlaylogId")]
    public long PlaylogIdLength;

    /// <summary>Above 7 the text sits outside the object.</summary>
    [FieldOffset(0x38)]
    [Source("1710410 and 1712410 compare it with 8 to find the text")]
    public long PlaylogIdCapacity;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x48)]
    public nint FD4Time;

    /// <summary>Time between two regular logs, in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("170F640 compares RegularLogTimer with it")]
    public float RegularLogInterval;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint FD4Time_58;

    /// <summary>Time since the last regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("170F640 counts it up every frame and starts again at 0 when it passes RegularLogInterval")]
    public float RegularLogTimer;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint FD4Time_68;

    /// <summary>Time since the first kind of detailed character logs was written.</summary>
    [FieldOffset(0x70)]
    [Source("170F640 counts it up and starts again at 0")]
    public float SeriousLogTimer1;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint FD4Time_78;

    /// <summary>Time since the second kind of detailed character logs was written.</summary>
    [FieldOffset(0x80)]
    [Source("170F640 counts it up and starts again at 0")]
    public float SeriousLogTimer2;

    /// <summary>Packed ID of the map the player was in at the last update.</summary>
    [FieldOffset(0xC8)]
    [Source("170F640 compares the player's map with it and writes CSPlaylog_ChangeMapInfo on a change")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xCC)]
    [Source("170F0A0 copies the count of the entered map")]
    public int MapVisitCount;

    [FieldOffset(0xD0)]
    [Source("first member of the map at D8")]
    public nint MapVisitsAllocator;

    /// <summary>Map from a map ID to how often the player went there.</summary>
    [FieldOffset(0xD8)]
    [Source("170F0A0 counts the entry of a map up when the player enters it")]
    public nint MapVisits;

    /// <summary>Number of maps visited.</summary>
    [FieldOffset(0xE0)]
    [Source("size of the map at MapVisits")]
    public long MapVisitsCount;

    /// <summary>The mission changed and still has to be logged.</summary>
    [FieldOffset(0xE8)]
    [Source("170F600 sets it (10D5D10); 170F640 then writes CSPlaylog_ChangeMissionInfo and clears it")]
    public bool HasMissionChanged;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEB)]
    public byte Unk_EB;
}
