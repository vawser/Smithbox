using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkbWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbWorld", Vtable = 0x2C48FD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA2)]
public unsafe struct hkbWorld
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Array of the scene modifiers applied to all characters</summary>
    [FieldOffset(0x18)]
    [Source("constructor 13A5CC0 creates nine modifiers and adds them")]
    public nint SceneModifiers;

    /// <summary>Number of scene modifiers</summary>
    [FieldOffset(0x20)]
    [Source("constructor 13A5CC0 raises it")]
    public int SceneModifierCount;

    /// <summary>Capacity of the scene modifier array</summary>
    [FieldOffset(0x24)]
    [Source("capacity of the hkArray at +18; its top bit says the memory is not owned")]
    public uint SceneModifierCapacity;

    /// <summary>Array of the behavior characters in the world</summary>
    [FieldOffset(0x28)]
    [Source("13A6580 takes a character out of it")]
    public nint Characters;

    /// <summary>Number of characters</summary>
    [FieldOffset(0x30)]
    [Source("13A6580 lowers it")]
    public int CharacterCount;

    /// <summary>Capacity of the character array</summary>
    [FieldOffset(0x34)]
    [Source("capacity of the hkArray at +28; its top bit says the memory is not owned")]
    public uint CharacterCapacity;

    /// <summary>Array of the listeners told about world events</summary>
    [FieldOffset(0x38)]
    [Source("13A7CA0 and 13A6580 call each world listener in it")]
    public nint Listeners;

    /// <summary>Number of listeners</summary>
    [FieldOffset(0x40)]
    [Source("13A7CA0 uses it as the count")]
    public int ListenerCount;

    /// <summary>Capacity of the listener array</summary>
    [FieldOffset(0x44)]
    [Source("capacity of the hkArray at +38; its top bit says the memory is not owned")]
    public uint ListenerCapacity;

    /// <summary>Upward direction of the world</summary>
    [FieldOffset(0x50)]
    [Source("constructor 13A5CC0 stores the direction given by 1016040, which is 0, 1, 0")]
    public Vector4 Up;

    /// <summary>Keeps track of characters attached to each other</summary>
    [FieldOffset(0x60)]
    [Source("inferred: constructor 13A5CC0 makes it with 13F4E20, and the scene modifiers for attachments get it")]
    public nint AttachmentManager;

    /// <summary>
    /// Connects behaviors to the physics world<br/>
    /// Points to a hkbnpPhysicsInterface<br/>
    /// </summary>
    [FieldOffset(0x68)]
    [Source("1016040 creates it; constructor 13A5CC0 stores it")]
    public nint PhysicsInterface;

    /// <summary>Memory used while the characters are updated</summary>
    [FieldOffset(0x70)]
    [Source("13A6BA0 (allocateWorkingData) creates it")]
    public nint WorkingData;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +C (UInt32); points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Tables that link event and variable names of characters to IDs</summary>
    [FieldOffset(0x80)]
    [Source("1017500 makes it; 13A6B00 stores it")]
    public nint SymbolLinkers;

    /// <summary>Whether the characters are updated in the tasks of the step rather than before them</summary>
    [FieldOffset(0x88)]
    [Source("13B9510 sets it from the kind of step it starts")]
    public bool UpdateInTasks;

    /// <summary>Where the step of the world is: 0 idle, 2 characters updated beforehand, 4 characters to be updated in the tasks, 3 finishing</summary>
    [FieldOffset(0x89)]
    [Source("13B9510 and 13B9340 move it on")]
    public byte StepState;

    /// <summary>Whether the tasks of the step are running</summary>
    [FieldOffset(0x8A)]
    [Source("13B9340 sets it")]
    public bool AreTasksRunning;

    /// <summary>Not named yet. Seen: passed as rcx to 16556D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Seconds of the last step</summary>
    [FieldOffset(0x9C)]
    [Source("13B9510 stores the step's time")]
    public float LastTimeStep;

    /// <summary>State of the simulation: 0 play, 1 pause, 2 step, 3 stop</summary>
    [FieldOffset(0xA0)]
    [Source("13B9340 checks it; 13A6720 turns 2 into 1 after the step")]
    public byte SimulationState;

    /// <summary>Whether motion moves the characters: 0 yes, 1 no</summary>
    [FieldOffset(0xA1)]
    [Source("13A7810 checks it")]
    public byte AccumulateMotionState;
}
