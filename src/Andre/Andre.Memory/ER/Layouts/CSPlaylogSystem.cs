using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlaylogSystemImp</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x2BEA380, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator used for the play logs.</summary>
    [FieldOffset(0x8)]
    [Source("log functions pass it to every play log they build")]
    public nint Allocator;

    /// <summary>True when play logs are collected.</summary>
    [FieldOffset(0x10)]
    [Source("checked before every play log is written")]
    public bool IsEnabled;

    /// <summary>Value of the setting that has the logs written locally.</summary>
    [FieldOffset(0x11)]
    [Source("user setting Debug.Report.Funnel.OutputLocal")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x12)]
    [Source("user setting Debug.Report.Funnel.SeriousPlaylog")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    [Source("first member of the string at 20")]
    public nint PlaylogIdAllocator;

    /// <summary>ID that all logs of the run share; holds a pointer to the text when PlaylogIdCapacity is above 7.</summary>
    [FieldOffset(0x20)]
    [Source("E3E5C0 writes the string as \"playlog_id\"")]
    public fixed char PlaylogId[8];

    /// <summary>Number of letters in PlaylogId.</summary>
    [FieldOffset(0x30)]
    [Source("string code uses it as the length")]
    public long PlaylogIdLength;

    /// <summary>Above 7 the text sits outside the object.</summary>
    [FieldOffset(0x38)]
    [Source("string code compares it with 8 to find the text")]
    public long PlaylogIdCapacity;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x48)]
    public nint FD4TimeTemplate_float;

    /// <summary>Time between two regular logs, in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("the timer after it is set back to this when CSPlaylog_RegularLog is written")]
    public float RegularLogInterval;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint FD4TimeTemplate_float_58;

    /// <summary>Time until the next regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("counted down every frame; writes CSPlaylog_RegularLog at 0")]
    public float RegularLogTimer;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint FD4TimeTemplate_float_68;

    /// <summary>Time until the first kind of detailed character logs is written.</summary>
    [FieldOffset(0x70)]
    [Source("E3DD20 counts it down and has characters logged at 0 (50BA80), only with IsSeriousPlaylogEnabled")]
    public float SeriousLogTimer1;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint FD4TimeTemplate_float_78;

    /// <summary>Time until the second kind of detailed character logs is written.</summary>
    [FieldOffset(0x80)]
    [Source("same as the timer before it, with its own interval")]
    public float SeriousLogTimer2;

    /// <summary>Packed ID of the map the player is in.</summary>
    [FieldOffset(0xC8)]
    [Source("compared with the player's map every frame; a change writes CSPlaylog_ChangeMapInfo")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xCC)]
    [Source("count stored for the map after a change; logged as play_num")]
    public int MapVisitCount;

    [FieldOffset(0xD0)]
    [Source("first member of the map at D8")]
    public nint MapVisitsAllocator;

    /// <summary>Map from a map ID to how often the player went there.</summary>
    [FieldOffset(0xD8)]
    [Source("E3D760 counts the entry of a map up when the player enters it")]
    public nint MapVisits;

    [FieldOffset(0xE0)]
    [Source("element count of the map at MapVisits")]
    public long MapVisitsCount;

    /// <summary>Number of restarts after a death.</summary>
    [FieldOffset(0xE8)]
    [Source("goes up in CSDeathRestartEvent Start")]
    public int DeathRestartCount;

    /// <summary>How the player came into the map: 0 = normal, 1 = warp to a Site of Grace, 2 = after a death.</summary>
    [FieldOffset(0xEC)]
    [Source("E44AA0 logs it as \"player_warping_type\"; the warp to a Site of Grace 59AF10 sets 1, the death restart 59FB20 sets 2, the map load step AF82E0 sets 0")]
    public byte RestartKind;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2448E0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 2448E0; points to an object: reads its +0 (UInt64); passed as r9 to 244D50.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x108)]
    [Source("first member of the vector at 110")]
    public nint SummonedBuddiesAllocator;

    /// <summary>First spirit ash whose summoning still has to be logged, 16 bytes each.</summary>
    [FieldOffset(0x110)]
    [Source("E3D880 adds one for a summoned spirit ash, E44FA0 writes them as CSPlaylog_SummonBuddy")]
    public nint SummonedBuddiesBegin;

    [FieldOffset(0x118)]
    [Source("end of the vector that starts at SummonedBuddiesBegin")]
    public nint SummonedBuddiesEnd;

    [FieldOffset(0x120)]
    [Source("vector end of storage")]
    public nint SummonedBuddiesCapacityEnd;
}
