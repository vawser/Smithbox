using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkbWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbWorld", Vtable = 0x2E26BD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA2)]
public unsafe struct hkbWorld
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Array of the scene modifiers applied to all characters</summary>
    [FieldOffset(0x18)]
    [Source("15DAE70 walks it")]
    public nint SceneModifiers;

    /// <summary>Number of scene modifiers</summary>
    [FieldOffset(0x20)]
    [Source("15DAE70 uses it as the count")]
    public int SceneModifierCount;

    /// <summary>Capacity of the scene modifier array</summary>
    [FieldOffset(0x24)]
    [Source("capacity of the hkArray at +18 (destructor 15DA2D0)")]
    public uint SceneModifierCapacity;

    /// <summary>Array of the behavior characters in the world</summary>
    [FieldOffset(0x28)]
    [Source("15DC4E0 takes a character out of it")]
    public nint Characters;

    /// <summary>Number of characters</summary>
    [FieldOffset(0x30)]
    [Source("15DC4E0 lowers it")]
    public int CharacterCount;

    /// <summary>Capacity of the character array</summary>
    [FieldOffset(0x34)]
    [Source("capacity of the hkArray at +28 (destructor 15DA2D0)")]
    public uint CharacterCapacity;

    /// <summary>Array of the listeners told about world events</summary>
    [FieldOffset(0x38)]
    [Source("15DBD60 and 15DC4E0 call each world listener in it")]
    public nint Listeners;

    /// <summary>Number of listeners</summary>
    [FieldOffset(0x40)]
    [Source("15DBD60 uses it as the count")]
    public int ListenerCount;

    /// <summary>Capacity of the listener array</summary>
    [FieldOffset(0x44)]
    [Source("capacity of the hkArray at +38 (destructor 15DA2D0)")]
    public uint ListenerCapacity;

    /// <summary>Upward direction of the world</summary>
    [FieldOffset(0x50)]
    [Source("D589E0 puts 0, 1, 0, 0 in the setup that constructor 15D9D40 copies from")]
    public Vector4 Up;

    /// <summary>Not named yet. Seen: copied to hkbAttachmentSceneModifier+18; passed as rcx to 16247A0; passed as rcx to 1624CA0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>
    /// Connects behaviors to the physics world<br/>
    /// Points to a hkbnpPhysicsInterface<br/>
    /// </summary>
    [FieldOffset(0x68)]
    [Source("D589E0 creates it (1B43440); constructor 15D9D40 stores it")]
    public nint PhysicsInterface;

    /// <summary>Memory used while the characters are updated</summary>
    [FieldOffset(0x70)]
    [Source("15DA910 (allocateWorkingData) creates it")]
    public nint WorkingData;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +C (UInt32); points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>
    /// Tables that link event and variable names of characters to IDs<br/>
    /// Points to a hkbSymbolLinkerContainer<br/>
    /// </summary>
    [FieldOffset(0x80)]
    [Source("constructor 15D9D40 makes it (D593F0); 15DC620 replaces it")]
    public nint SymbolLinkers;

    /// <summary>Whether the characters are updated in the tasks of the step rather than before them</summary>
    [FieldOffset(0x88)]
    [Source("15EDDF0 updates the characters itself (15DCD40) only when it is not set; 15EDE50 stores it")]
    public bool UpdateInTasks;

    /// <summary>Where the step of the world is: 0 idle, 2 characters updated beforehand, 4 characters to be updated in the tasks, 3 finishing</summary>
    [FieldOffset(0x89)]
    [Source("15EDDF0 writes 4 when UpdateInTasks is set, else updates the characters and writes 2; 15EE5E0 writes 3, then 0 at the end")]
    public byte StepState;

    /// <summary>Whether the tasks of the step are running</summary>
    [FieldOffset(0x8A)]
    [Source("15EE5E0 sets it around the run of the tasks")]
    public bool AreTasksRunning;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Seconds of the last step</summary>
    [FieldOffset(0x9C)]
    [Source("15EDDF0 stores its argument")]
    public float LastTimeStep;

    /// <summary>State of the simulation: 0 play, 1 pause, 2 step, 3 stop</summary>
    [FieldOffset(0xA0)]
    [Source("15EE5E0 skips its work at 1 and 3")]
    public byte SimulationState;

    /// <summary>Whether motion moves the characters: 0 yes, 1 no</summary>
    [FieldOffset(0xA1)]
    [Source("15DB8D0 moves the character with the motion only at 0")]
    public byte AccumulateMotionState;
}
