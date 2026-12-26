using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPlaylogSystemImp. Builds play logs, records of what the player does. In this game the two functions that should write them (2621250 and 2621260) are empty, so nothing is recorded.</summary>
[GameClass("NS_SPRJ::SprjPlaylogSystemImp", Vtable = 0x2BC2530, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct SprjPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator used for the play logs.</summary>
    [FieldOffset(0x8)]
    [Source("log functions pass it to every play log they build")]
    public nint Allocator;

    /// <summary>True when play logs are built.</summary>
    [FieldOffset(0x10)]
    [Source("1195860 passes the setting Debug.Playlog.CollectLog, off by default; debug menu 1180800 \"CollectLog\"; checked before every play log is written")]
    public bool IsEnabled;

    /// <summary>Picks one of two write functions, which are both empty in this game.</summary>
    [FieldOffset(0x11)]
    [Source("117F210 reads the engine setting Debug.Report.Funnel.OutputLocal, on by default; debug menu 1180800 \"OutputLocal\"; tested by 1180A10")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x12)]
    [Source("117F210 reads the engine setting Debug.Report.Funnel.SeriousPlaylog, off by default; 1180AE0 sets it")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    [Source("first member of the string at 20")]
    public nint PlaylogIdAllocator;

    /// <summary>ID that all logs of the run share; holds a pointer to the text when PlaylogIdCapacity is above 7.</summary>
    [FieldOffset(0x20)]
    [Source("1180AE0 writes the string as \"playlog_id\"")]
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
    [Source("debug menu 1180800 \"CollectIntervalTime\"; 117FF50 sets the timer after it back to this")]
    public float RegularLogInterval;

    /// <summary>Time until the next regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("117FF50 counts it down and has the regular log written at 0")]
    public float RegularLogTimer;

    /// <summary>Time until the first kind of detailed character logs is written.</summary>
    [FieldOffset(0x70)]
    [Source("117FF50 counts it down and has characters logged at 0 (A4C260), only with IsSeriousPlaylogEnabled; set back to 2 seconds")]
    public float SeriousLogTimer1;

    /// <summary>Time until the second kind of detailed character logs is written.</summary>
    [FieldOffset(0x80)]
    [Source("117FF50 counts it down in the same way and sets it back to 15 seconds")]
    public float SeriousLogTimer2;

    [FieldOffset(0x88)]
    [Source("first member of the map at 90")]
    public nint EventTimersAllocator;

    /// <summary>Running time measurements that events started, by number.</summary>
    [FieldOffset(0x90)]
    [Source("657AA0 (EMEVD 2013[02] and 2013[03]) starts and stops them through 117C010 and 117C280, 117C2F0 counts them up")]
    public nint EventTimers;

    [FieldOffset(0x98)]
    [Source("element count of the map at EventTimers")]
    public long EventTimersCount;

    [FieldOffset(0xA8)]
    [Source("first member of the map at B0")]
    public nint PlayTimersAllocator;

    /// <summary>Running time measurements that the game itself started, by number.</summary>
    [FieldOffset(0xB0)]
    [Source("1180340 starts number 0, how long the player stays alive, 1180360 ends it")]
    public nint PlayTimers;

    [FieldOffset(0xB8)]
    [Source("element count of the map at PlayTimers")]
    public long PlayTimersCount;

    /// <summary>Packed ID of the map the player is in.</summary>
    [FieldOffset(0xC8)]
    [Source("117FF50 compares it with the player's map every frame; a change writes SprjPlaylog_ChangeMapInfo")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xCC)]
    [Source("117FB20 stores the count of the map after a change; 1180A10 writes it as \"play_num\"")]
    public int MapVisitCount;

    [FieldOffset(0xD0)]
    [Source("first member of the map at D8")]
    public nint MapVisitsAllocator;

    /// <summary>Map from a map ID to how often the player went there.</summary>
    [FieldOffset(0xD8)]
    [Source("117FB20 counts the entry of a map up when the player enters it")]
    public nint MapVisits;

    [FieldOffset(0xE0)]
    [Source("element count of the map at MapVisits")]
    public long MapVisitsCount;
}
