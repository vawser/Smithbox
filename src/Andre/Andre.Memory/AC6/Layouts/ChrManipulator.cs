using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrManipulator. Decides how a character moves and turns, for example from the pad, the AI or another player's game</summary>
[GameClass("CS::ChrManipulator", Vtable = 0x37D7C88, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wanted movement, 1 at full tilt of the stick.</summary>
    [FieldOffset(0x10)]
    [Source("setter 711F10")]
    public Vector4 MoveInput;

    /// <summary>Angle the character should turn or look by (radians).</summary>
    [FieldOffset(0x20)]
    [Source("setter 711C00, whose debug text calls it lookAngle")]
    public Vector4 LookAngle;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrManipulator+100); used in shufps with CS::ChrManipulator+100; shufps CS::ChrManipulator+100.</summary>
    [FieldOffset(0x100)]
    public float Unk_100;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrManipulator+104).</summary>
    [FieldOffset(0x104)]
    public float Unk_104;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrManipulator+108).</summary>
    [FieldOffset(0x108)]
    public float Unk_108;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrManipulator+10C).</summary>
    [FieldOffset(0x10C)]
    public float Unk_10C;

    /// <summary>Character that is controlled.</summary>
    [FieldOffset(0x170)]
    [Source("703700 stores the character")]
    public ChrIns* Owner;
}
