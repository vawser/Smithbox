using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSChrHookshotModule points to at 0x20. It has no vtable, so the game doesn't tell its name. A place or a character the claw shot aims at or has hit.</summary>
[GameClass("CS::CSChrHookshotModule+20", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct HookshotTarget
{
    /// <summary>The other fields are filled.</summary>
    [FieldOffset(0x0)]
    [Source("4456F0 and 448000 set it; 447B60 and 447D70 do nothing without it")]
    public bool IsSet;

    /// <summary>Something was hit; otherwise Position is the end of the ray.</summary>
    [FieldOffset(0x1)]
    [Source("4456F0 sets it when the ray hit something within range")]
    public bool IsHit;

    /// <summary>Handle of what was hit, -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("4456F0 and 448000 store the handle of the character or object")]
    public ulong TargetHandle;

    /// <summary>Number of the hit part of the character, -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("447D70 gets the place of this part of the character from ChrCtrl")]
    public int TargetBodyIndex;

    /// <summary>Hit place relative to the hit part, so that it follows a moving target.</summary>
    [FieldOffset(0x20)]
    [Source("447D70 turns it with the matrix of the hit part to get the present place")]
    public Vector4 LocalPosition;

    /// <summary>World position of the hit.</summary>
    [FieldOffset(0x30)]
    [Source("4456F0 stores the place the ray hit; 447B60 puts the aim marker there")]
    public Vector4 Position;
}
