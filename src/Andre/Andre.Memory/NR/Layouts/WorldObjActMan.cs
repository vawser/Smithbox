using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldObjActManImpl. Its size isn't known: the struct ends at the last field found. Holds the object acts (doors, levers, chests) of every loaded map block</summary>
[GameClass("CS::CSWorldObjActManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x65A1)]
public unsafe struct WorldObjActMan
{
    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x0)]
    [Source("same place and use as in ER; NR's constructor was not found, the destructor 5DCCD0 only tests it for null")]
    public nint WorldRes;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x8)]
    [Source("counts the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x10)]
    [Source("5DCCD0 walks it in steps of 0x88 bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x18)]
    [Source("counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x20)]
    [Source("5DCCD0 walks it in steps of 0xA8 bytes")]
    public nint Blocks;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x28)]
    [Source("counts the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x30)]
    [Source("5DCCD0 walks it in steps of 0x90 bytes")]
    public nint GridAreas;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x6480)]
    [Source("first of the pointers that 5DD0A0 and 5DD730 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x6570)]
    [Source("5DD730 calls that many areas from the pointer array before it")]
    public int AllAreaCount;

    /// <summary>The open world area in use. Maps m20 to m53 and m89 are looked up in it because they have no area of their own.</summary>
    [FieldOffset(0x6578)]
    [Source("5DD730 and 5DD3D0 take it for maps m20 to m53 and m89 instead of searching the area list")]
    public nint LastGridArea;

    /// <summary>Seconds between checks for object act states from other players; 0 checks every frame.</summary>
    [FieldOffset(0x6588)]
    [Source("5DD730 sets the timer to it when it runs out, and checks every update when it is 0")]
    public float ReceiveInterval;

    /// <summary>Seconds until the next check.</summary>
    [FieldOffset(0x6598)]
    [Source("5DD730 subtracts delta time and checks when it reaches 0")]
    public float ReceiveTimer;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x65A0)]
    public byte Unk_65A0;
}
