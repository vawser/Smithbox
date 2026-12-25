using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGoalBase</summary>
[GameClass("CS::CSGoalBase", Vtable = 0x37A8250, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSGoalBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("string allocator")]
    public nint NameAllocator;

    /// <summary>Name of the goal in single-byte text. With 16 letters or more this holds a pointer to the text instead.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5D7760 stores its name argument")]
    public fixed byte Name[16];

    [FieldOffset(0x20)]
    [Source("string length, set with Name")]
    public long NameLength;

    [FieldOffset(0x28)]
    [Source("string capacity; Name is a pointer when it is 16 or more")]
    public long NameCapacity;

    [FieldOffset(0x38)]
    [Source("string allocator")]
    public nint ActivateNameAllocator;

    /// <summary>Name of the Lua function that starts the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0x40)]
    [Source("5D7760 stores the name with _Activate added")]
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
    [Source("5DD190 runs the script function of this name when the goal updates")]
    public fixed byte UpdateName[16];

    [FieldOffset(0x80)]
    [Source("string length")]
    public long UpdateNameLength;

    [FieldOffset(0x88)]
    [Source("string capacity, 5DD190 reads UpdateName as a pointer when it is 16 or more")]
    public long UpdateNameCapacity;

    [FieldOffset(0x98)]
    [Source("string allocator")]
    public nint TerminateNameAllocator;

    /// <summary>Name of the Lua function that ends the goal; with 16 letters or more a pointer to the text.</summary>
    [FieldOffset(0xA0)]
    [Source("5D7760 stores the name with _Terminate added")]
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
    [Source("5D7760 stores the name with _Interupt added")]
    public fixed byte InterruptName[16];

    [FieldOffset(0xE0)]
    [Source("string length")]
    public long InterruptNameLength;

    [FieldOffset(0xE8)]
    [Source("string capacity")]
    public long InterruptNameCapacity;

    /// <summary>ID the scripts use for the goal.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor 5D7760 stores its ID argument; 5DCFD0 hands it to the script function SetupScriptGoalInfo")]
    public int GoalId;

    /// <summary>The goal's update function is not called.</summary>
    [FieldOffset(0xFC)]
    [Source("the Lua command REGISTER_GOAL_NO_UPDATE writes it through 65A920")]
    public bool NoUpdate;

    /// <summary>The goal's interrupt function is not called.</summary>
    [FieldOffset(0xFD)]
    [Source("the Lua command REGISTER_GOAL_NO_INTERUPT writes it through 65A8C0")]
    public bool NoInterrupt;

    /// <summary>The goal has no goals of its own below it.</summary>
    [FieldOffset(0xFE)]
    [Source("the Lua command REGISTER_GOAL_NO_SUB_GOAL writes it through 65A8F0 and 1CD5015")]
    public bool NoSubGoal;

    /// <summary>The goal walks around other characters.</summary>
    [FieldOffset(0xFF)]
    [Source("the Lua command REGISTER_GOAL_USE_AVOID_CHR writes it through 65AB40")]
    public bool UseAvoidChr;

    /// <summary>Shortest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x100)]
    [Source("the Lua command REGISTER_GOAL_UPDATE_TIME writes it through 65A950; starts as 0.1")]
    public float UpdateIntervalMin;

    /// <summary>Longest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x104)]
    [Source("the Lua command REGISTER_GOAL_UPDATE_TIME writes it through 65A950")]
    public float UpdateIntervalMax;

    [FieldOffset(0x110)]
    [Source("list allocator")]
    public nint ParamNamesAllocator;

    /// <summary>Head of the list of the goal's parameter names, for debugging.</summary>
    [FieldOffset(0x118)]
    [Source("destructor 5D7EB0 frees the list; the goal constructors such as 5D72E0 add texts to it")]
    public nint ParamNamesHead;

    [FieldOffset(0x120)]
    [Source("list size beside its head")]
    public long ParamNameCount;
}
