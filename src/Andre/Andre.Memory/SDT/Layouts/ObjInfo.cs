using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x18. It has no vtable, so the game doesn't tell its name. What is fixed about an object: its param row and its part in the map file</summary>
[GameClass("NS_SPRJ::ObjIns+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct ObjInfo
{
    /// <summary>ObjectParam row of the object.</summary>
    [FieldOffset(0x0)]
    [Source("86F3F0 looks the ObjectParam row up; the getters 870470 to 871190 read it")]
    public nint Param;

    /// <summary>ID of the ObjectParam row, the number in the model name.</summary>
    [FieldOffset(0x8)]
    [Source("86F3F0 makes it from the model name with E9F140")]
    public int ParamId;

    /// <summary>The object's part in the map file.</summary>
    [FieldOffset(0x10)]
    [Source("86F3F0 stores its argument; 870700 reads position and rotation through it")]
    public SprjMsbPartsObj* MsbPart;

    /// <summary>Number of the map block among the loaded blocks.</summary>
    [FieldOffset(0x1B)]
    [Source("876800 finds the map block in the world managers with it")]
    public sbyte BlockIndex;

    /// <summary>Draw groups of the part, one bit each: the object is drawn while one of them is on.</summary>
    [FieldOffset(0x20)]
    [Source("86F3F0 copies them with 10A7670, the same getter as for the draw groups of a collision (9B5310)")]
    public fixed uint DrawGroups[8];

    /// <summary>Groups in which the object is kept loaded, one bit each.</summary>
    [FieldOffset(0x40)]
    [Source("86F3F0 copies them with 10A7520, the same getter as for the backread groups of a collision (9B5310), or DrawGroups when all are empty")]
    public fixed uint BackreadGroups[8];
}
