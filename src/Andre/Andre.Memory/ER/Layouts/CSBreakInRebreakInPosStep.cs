using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBreakInRebreakInPosStep</summary>
[GameClass("CS::CSBreakInRebreakInPosStep", Vtable = 0x2B3B908, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSBreakInRebreakInPosStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSBreakInRebreakInPosStep Base;

    /// <summary>Map block of the place where the player appears</summary>
    [FieldOffset(0xA8)]
    [Source("A11670 passes it and BlockPosition on to draw the place for debugging")]
    public int BlockId;

    /// <summary>Place inside the map block</summary>
    [FieldOffset(0xAC)]
    [Source("A11670 has 61F420 turn it into a position in the world")]
    public Vector3 BlockPosition;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xBC)]
    public byte Unk_BC;
}
