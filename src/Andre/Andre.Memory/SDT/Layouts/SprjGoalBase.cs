using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGoalBase. Code of one kind of goal, shared by all AIs.</summary>
[GameClass("NS_SPRJ::SprjGoalBase", Vtable = 0x294BB60, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct SprjGoalBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("string allocator")]
    public nint NameAllocator;

    /// <summary>Name of the goal in single-byte text. With 16 letters or more this holds a pointer to the text instead.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5C5170 stores its name argument")]
    public fixed byte Name[16];

    [FieldOffset(0x20)]
    [Source("string length, set with Name in 5C5170")]
    public long NameLength;

    /// <summary>16 or more when Name holds a pointer.</summary>
    [FieldOffset(0x28)]
    [Source("string capacity, constructor 5C5170 starts it at 15")]
    public long NameCapacity;

    [FieldOffset(0x38)]
    [Source("string allocator")]
    public nint ActivateNameAllocator;

    /// <summary>Name of the Lua function that starts the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0x40)]
    [Source("5C5170 stores the name with _Activate added")]
    public fixed byte ActivateName[16];

    [FieldOffset(0x50)]
    [Source("string length")]
    public long ActivateNameLength;

    [FieldOffset(0x58)]
    [Source("string capacity")]
    public long ActivateNameCapacity;

    [FieldOffset(0x68)]
    [Source("string allocator")]
    public nint UpdateNameAllocator;

    /// <summary>Name of the Lua function that runs while the goal is active; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0x70)]
    [Source("5C5170 stores the name with _Update added")]
    public fixed byte UpdateName[16];

    [FieldOffset(0x80)]
    [Source("string length")]
    public long UpdateNameLength;

    [FieldOffset(0x88)]
    [Source("string capacity")]
    public long UpdateNameCapacity;

    [FieldOffset(0x98)]
    [Source("string allocator")]
    public nint TerminateNameAllocator;

    /// <summary>Name of the Lua function that ends the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0xA0)]
    [Source("5C5170 stores the name with _Terminate added")]
    public fixed byte TerminateName[16];

    [FieldOffset(0xB0)]
    [Source("string length")]
    public long TerminateNameLength;

    [FieldOffset(0xB8)]
    [Source("string capacity")]
    public long TerminateNameCapacity;

    [FieldOffset(0xC8)]
    [Source("string allocator")]
    public nint InterruptNameAllocator;

    /// <summary>Name of the Lua function that answers interrupts; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0xD0)]
    [Source("5C5170 stores the name with _Interupt added")]
    public fixed byte InterruptName[16];

    [FieldOffset(0xE0)]
    [Source("string length")]
    public long InterruptNameLength;

    [FieldOffset(0xE8)]
    [Source("string capacity")]
    public long InterruptNameCapacity;

    /// <summary>ID the scripts use for the goal.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor 5C5170 stores its ID argument; 5CB0D0 hands it to the script function SetupScriptGoalInfo")]
    public int GoalId;

    /// <summary>The goal's update function is not called. Its sub goals still run.</summary>
    [FieldOffset(0xFC)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_UPDATE, 5E6DD0, writes it through 64CC80; 5D06C0 then leaves out the update function")]
    public bool NoUpdate;

    /// <summary>The goal doesn't answer interrupts.</summary>
    [FieldOffset(0xFD)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_INTERUPT, 5E6D10, writes it through 64CC20; 5CFBD0 then doesn't give the goal the interrupt")]
    public bool NoInterrupt;

    /// <summary>The goal works without sub goals.</summary>
    [FieldOffset(0xFE)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_SUB_GOAL, 5E6D70, writes it through 64CC50; 5CADA0 adds goal 2033 when a goal starts without a sub goal unless it is set")]
    public bool NoSubGoal;

    /// <summary>A goal that starts without a sub goal gets goal 2033 as one, unless NoSubGoal is set.</summary>
    [FieldOffset(0xFF)]
    [Source("constructor 5C5170 fills it from the setting AI.Goal.EmptySubGoalErrorAddGoal (979860); 5CADA0 adds goal 2033 only with it")]
    public bool AddsGoalWhenEmpty;

    /// <summary>While the goal runs, the AI looks for characters in its way and makes room for them.</summary>
    [FieldOffset(0x100)]
    [Source("the function of the Lua command REGISTER_GOAL_USE_AVOID_CHR, 5E6EA0, writes it through 64CE00; 5CFD20 reads it for the search for characters in the way (5ABCC0) and for CsAiAvoidChrMoveBehavior (5ABC60)")]
    public bool UseAvoidChr;

    /// <summary>Shortest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x104)]
    [Source("the function of the Lua command REGISTER_GOAL_UPDATE_TIME, 5E6E30, writes it; 5C6700 picks a time between it and UpdateIntervalMax")]
    public float UpdateIntervalMin;

    /// <summary>Longest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x108)]
    [Source("the function of the Lua command REGISTER_GOAL_UPDATE_TIME, 5E6E30, writes it; 5C6700 picks a time between UpdateIntervalMin and it")]
    public float UpdateIntervalMax;

    [FieldOffset(0x110)]
    [Source("list allocator")]
    public nint ParamNamesAllocator;

    /// <summary>Head of the list of the goal's parameter names, for debugging.</summary>
    [FieldOffset(0x118)]
    [Source("5C6770 adds a number and a name for each parameter, the constructors of the goals call it; the destructor 5C5930 clears the list")]
    public nint ParamNamesHead;

    [FieldOffset(0x120)]
    [Source("list size beside its head")]
    public long ParamNameCount;
}
