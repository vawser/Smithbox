using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrActPntSlot. Makes and moves the lock-on points of one character: dummy polys 220 to 227, 228 for the camera and 270 to 277</summary>
[GameClass("NS_SPRJ::ChrActPntSlot", Vtable = 0x2A1FEE0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct ChrActPntSlot
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public ushort Unk_C;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: and FFFEh; or a calculation with the result of 9CF7E0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ushort Unk_20;

    /// <summary>Number of points of the character</summary>
    [FieldOffset(0x22)]
    [Source("9D3200 stores the number of points it adds to the list")]
    public short PointCount;

    /// <summary>Memory source of Points</summary>
    [FieldOffset(0x28)]
    [Source("constructor 9D2D10 sets it before the list pointers")]
    public nint PointsAllocator;

    /// <summary>First of the character's points</summary>
    [FieldOffset(0x30)]
    [Source("9D3470 walks entries of 16 bytes: a float with the seconds the point stays after it was turned off, then its LockOnPoint")]
    public nint PointsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x38)]
    [Source("9D3200 adds entries here")]
    public nint PointsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x40)]
    [Source("9D3200 compares the room with the number of points")]
    public nint PointsCapacityEnd;
}
