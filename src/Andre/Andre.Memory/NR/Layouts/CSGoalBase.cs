using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGoalBase. Code of one kind of goal, shared by all AIs.</summary>
[GameClass("CS::CSGoalBase", Vtable = 0x2C029E0, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSGoalBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("string allocator; destructor 2D4060 frees the string with it")]
    public nint NameAllocator;

    /// <summary>Name of the goal in single-byte text. With 16 letters or more this holds a pointer to the text instead.</summary>
    [FieldOffset(0x10)]
    [Source("first of the five strings the constructor 2D3D10 sets up and 2D4060 frees; the four after it hold the names of the goal's functions")]
    public fixed byte Name[16];

    [FieldOffset(0x20)]
    [Source("string length")]
    public long NameLength;

    [FieldOffset(0x28)]
    [Source("string capacity")]
    public long NameCapacity;

    [FieldOffset(0x38)]
    [Source("string allocator, 2D3D10 and 2D4060")]
    public nint ActivateNameAllocator;

    /// <summary>Name of the Lua function that starts the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0x40)]
    [Source("inferred: string between the goal's name and the update function's name in 2D3D10 and 2D4060, the order Name, Activate, Update, Terminate, Interrupt")]
    public fixed byte ActivateName[16];

    [FieldOffset(0x50)]
    [Source("string length")]
    public long ActivateNameLength;

    [FieldOffset(0x58)]
    [Source("string capacity")]
    public long ActivateNameCapacity;

    [FieldOffset(0x68)]
    [Source("string allocator, 2D4060")]
    public nint UpdateNameAllocator;

    /// <summary>Name of the Lua function that runs while the goal is active; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0x70)]
    [Source("2DAE10 runs the script function of this name when the goal updates")]
    public fixed byte UpdateName[16];

    [FieldOffset(0x80)]
    [Source("string length")]
    public long UpdateNameLength;

    [FieldOffset(0x88)]
    [Source("string capacity, 2DAE10 reads UpdateName as a pointer when it is 16 or more")]
    public long UpdateNameCapacity;

    [FieldOffset(0x98)]
    [Source("string allocator, 2D4060")]
    public nint TerminateNameAllocator;

    /// <summary>Name of the Lua function that ends the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0xA0)]
    [Source("2DAD60 runs the script function of this name when the goal ends")]
    public fixed byte TerminateName[16];

    [FieldOffset(0xB0)]
    [Source("string length")]
    public long TerminateNameLength;

    [FieldOffset(0xB8)]
    [Source("string capacity, tested by 2DAD60")]
    public long TerminateNameCapacity;

    [FieldOffset(0xC8)]
    [Source("string allocator, 2D4060")]
    public nint InterruptNameAllocator;

    /// <summary>Name of the Lua function that answers interrupts; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0xD0)]
    [Source("last string freed by 2D4060; 2DAC70 runs its script function on an interrupt when the goal has no Lua table")]
    public fixed byte InterruptName[16];

    [FieldOffset(0xE0)]
    [Source("string length")]
    public long InterruptNameLength;

    [FieldOffset(0xE8)]
    [Source("string capacity, 2D4060")]
    public long InterruptNameCapacity;

    /// <summary>ID the scripts use for the goal.</summary>
    [FieldOffset(0xF8)]
    [Source("2DA9B0 hands it to the script function SetupScriptGoalInfo, 3281D0")]
    public int GoalId;

    /// <summary>The goal's update function is not called.</summary>
    [FieldOffset(0xFC)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_UPDATE, 333E20, writes it")]
    public bool NoUpdate;

    /// <summary>The goal doesn't answer interrupts.</summary>
    [FieldOffset(0xFD)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_INTERUPT, 333C80, writes it")]
    public bool NoInterrupt;

    /// <summary>The goal works without sub goals.</summary>
    [FieldOffset(0xFE)]
    [Source("the function of the Lua command REGISTER_GOAL_NO_SUB_GOAL, 333D50, writes it; 2DA9B0 tests it when a goal starts")]
    public bool NoSubGoal;

    /// <summary>Set for goals registered to keep out of other characters' way.</summary>
    [FieldOffset(0xFF)]
    [Source("the function of the Lua command REGISTER_GOAL_USE_AVOID_CHR, 3341B0, writes it")]
    public bool UseAvoidChr;

    /// <summary>Shortest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x100)]
    [Source("2D4FB0 picks a time between it and UpdateIntervalMax")]
    public float UpdateIntervalMin;

    /// <summary>Longest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x104)]
    [Source("2D4FB0 picks a time between UpdateIntervalMin and it")]
    public float UpdateIntervalMax;

    [FieldOffset(0x110)]
    [Source("list allocator, 2D5000 and 2D4060")]
    public nint ParamNamesAllocator;

    /// <summary>Head of the list of the goal's parameter names, for debugging.</summary>
    [FieldOffset(0x118)]
    [Source("2D5000 adds a number and a name for each parameter, called by the goals' constructors")]
    public nint ParamNamesHead;

    [FieldOffset(0x120)]
    [Source("list size beside its head, raised by 2D5000")]
    public long ParamNameCount;
}
