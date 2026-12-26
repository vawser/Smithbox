using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FaceData. Face of one player character.</summary>
[GameClass("NS_SPRJ::FaceData", Vtable = 0x29C7440, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct FaceData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>All face settings as they are saved. The second number in it is the version of the block, 3 in this game.</summary>
    [FieldOffset(0x14)]
    [Source("7AF530 saves 240 bytes from here, 7AEFE0 loads them; 7AF640 copies a new face in and turns version 2 into 3")]
    public fixed byte FaceBlock[240];

    /// <summary>Player this face belongs to, null for a face on its own.</summary>
    [FieldOffset(0x110)]
    [Source("argument of constructor 7AE460, null in constructor 7AE4D0")]
    public PlayerGameData* PlayerGameData;
}
