using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldObjActManImpl. Holds the object acts (doors, levers, chests) of every loaded map block</summary>
[GameClass("CS::CSWorldObjActManImpl", Vtable = 0x2A71738, Size = 0x9F60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F60)]
public unsafe struct WorldObjActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument, block and area info is taken from it")]
    public nint WorldRes;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x18)]
    [Source("counts the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x20)]
    [Source("entries of 0x90 bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("entries of 0xB8 bytes")]
    public nint Blocks;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x38)]
    [Source("counts the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x40)]
    [Source("array the grid area loops walk")]
    public nint GridAreas;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x9DA0)]
    [Source("first of the pointers that 5C3E10 walks, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x9EB0)]
    [Source("counts the pointer array before it")]
    public int AllAreaCount;

    /// <summary>Linked list of object act states to apply after a delay; looks unused.</summary>
    [FieldOffset(0x9F18)]
    [Source("inferred: 5C4BA0 counts down 10 seconds in each entry (map ID, object act index, state) and then sets the state if the act differs; received states start the time again; no code was found that adds an entry")]
    public nint PendingSyncList;

    /// <summary>Number of states waiting to be applied.</summary>
    [FieldOffset(0x9F20)]
    [Source("inferred: lowered with the list before it, no code was found that raises it")]
    public int PendingSyncCount;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x9F28)]
    public nint FD4TimeTemplate_float;

    /// <summary>Seconds between checks for object act states from other players; 0 checks every frame.</summary>
    [FieldOffset(0x9F30)]
    [Source("ReceiveTimer is reset to it, constructor sets 0 and 5C4840 then checks every update")]
    public float ReceiveInterval;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x9F38)]
    public nint FD4TimeTemplate_float_9F38;

    /// <summary>Seconds until the next check.</summary>
    [FieldOffset(0x9F40)]
    [Source("5C4840 subtracts delta time and checks when it reaches 0")]
    public float ReceiveTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x9F48)]
    public ushort Unk_9F48;
}
