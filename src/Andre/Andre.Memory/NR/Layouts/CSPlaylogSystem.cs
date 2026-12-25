using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlaylogSystemImp</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x2CCC8D8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator used for the play logs.</summary>
    [FieldOffset(0x8)]
    [Source("log functions F7FBA0, F81700 and more pass it to every play log they build")]
    public nint Allocator;

    /// <summary>True when play logs are collected.</summary>
    [FieldOffset(0x10)]
    [Source("F7EF40 and 27 more check it before a play log is written")]
    public bool IsEnabled;

    /// <summary>True has the logs written locally.</summary>
    [FieldOffset(0x11)]
    [Source("F7FAD0 checks it")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x12)]
    [Source("F7EF40 checks it before CSPlaylog_SeriousPlaylogInfo")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    [Source("first member of the string at 20")]
    public nint PlaylogIdAllocator;

    /// <summary>ID that all logs of the run share; holds a pointer to the text when PlaylogIdCapacity is above 7.</summary>
    [FieldOffset(0x20)]
    [Source("F7F520 builds the text from the system, mode, date and time; the logs carry it")]
    public fixed char PlaylogId[8];

    /// <summary>Number of letters in PlaylogId.</summary>
    [FieldOffset(0x30)]
    [Source("string code uses it as the length")]
    public long PlaylogIdLength;

    /// <summary>Above 7 the text sits outside the object.</summary>
    [FieldOffset(0x38)]
    [Source("string code compares it with 8 to find the text")]
    public long PlaylogIdCapacity;

    /// <summary>Time between two regular logs, in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("F7EF40 sets RegularLogTimer back to it after CSPlaylog_RegularLog")]
    public float RegularLogInterval;

    /// <summary>Time until the next regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("F7EF40 counts it down and writes CSPlaylog_RegularLog")]
    public float RegularLogTimer;

    /// <summary>Time until the first kind of detailed character logs is written.</summary>
    [FieldOffset(0x70)]
    [Source("F7EF40 counts it down and has characters logged at 0 (51B800), only with IsSeriousPlaylogEnabled")]
    public float SeriousLogTimer1;

    /// <summary>Time until the second kind of detailed character logs is written.</summary>
    [FieldOffset(0x80)]
    [Source("same as the timer before it, with its own interval")]
    public float SeriousLogTimer2;

    /// <summary>Game mode the running PlaylogId was made for.</summary>
    [FieldOffset(0xC8)]
    [Source("F7EF40 compares it with GameDataMan GameMode; a change makes a new PlaylogId (F7F520)")]
    public byte CurrentGameMode;

    /// <summary>Packed ID of the map the player is in.</summary>
    [FieldOffset(0xCC)]
    [Source("F7EF40 compares it with the player's map; a change writes CSPlaylog_ChangeMapInfo")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xD0)]
    [Source("F7EF40 stores it; F7FAD0 logs it as play_num")]
    public int MapVisitCount;

    [FieldOffset(0xD8)]
    [Source("first member of the map at E0")]
    public nint MapVisitsAllocator;

    /// <summary>Map from a map ID to how often the player went there.</summary>
    [FieldOffset(0xE0)]
    [Source("F7EF40 counts the entry of a map up when the player enters it")]
    public nint MapVisits;

    [FieldOffset(0xE8)]
    [Source("element count of the map at MapVisits")]
    public long MapVisitsCount;

    /// <summary>Number of restarts after a death.</summary>
    [FieldOffset(0xF0)]
    [Source("F7EEB0 counts it up, F7EE50 reads it")]
    public int DeathRestartCount;

    /// <summary>How the player came into the map: 0 = normal, 1 = warp to a Site of Grace, 2 = after a death.</summary>
    [FieldOffset(0xF4)]
    [Source("F7EF00 stores it; 5C0C20 sets 1 (same code as the warp to a Site of Grace in ER), the death restart 5C2770 sets 2, C347D0 sets 0; F84DF0 logs it as \"player_warping_type\"")]
    public byte RestartKind;

    [FieldOffset(0xF8)]
    [Source("first member of the set at 100")]
    public nint LoggedMapPointsAllocator;

    /// <summary>WorldMapPointParam rows whose first visit was already logged.</summary>
    [FieldOffset(0x100)]
    [Source("F842D0 (CSPlaylog_EnterMapPoint) checks it (F7ED20) and adds the point (F7EAF0)")]
    public nint LoggedMapPoints;

    [FieldOffset(0x108)]
    [Source("element count of the set at LoggedMapPoints")]
    public long LoggedMapPointCount;

    [FieldOffset(0x110)]
    [Source("first member of the vector at 118")]
    public nint SummonedBuddiesAllocator;

    /// <summary>First summoned ally whose summoning still has to be logged.</summary>
    [FieldOffset(0x118)]
    [Source("F7EF40 hands the vector to F852B0, which writes CSPlaylog_SummonBuddy")]
    public nint SummonedBuddiesBegin;

    [FieldOffset(0x120)]
    [Source("end of the vector that starts at SummonedBuddiesBegin")]
    public nint SummonedBuddiesEnd;

    [FieldOffset(0x128)]
    [Source("vector end of storage")]
    public nint SummonedBuddiesCapacityEnd;
}
