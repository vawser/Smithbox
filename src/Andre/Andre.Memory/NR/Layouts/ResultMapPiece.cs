using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x190C. It has no vtable, so the game doesn't tell its name. One piece the world map was made of.</summary>
[GameClass("CS::ResultTrackData+190C", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct ResultMapPiece
{
    /// <summary>Number of the piece.</summary>
    [FieldOffset(0x0)]
    [Source("90F2D0 finds the piece by it")]
    public int PieceId;
}
