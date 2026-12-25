using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldSoundManImp points to at 0x5C30. It has no vtable, so the game doesn't tell its name. Keeps the sound occlusion boxes, the portals between them and the routes sound takes through them</summary>
[GameClass("CS::WorldSoundManImp+5C30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1507)]
public unsafe struct SoundOcclusionMan
{
    /// <summary>Map of the occlusion boxes (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("std::map {allocator, head, count}; the loader adds the occlusion boxes first")]
    public nint Boxes;

    /// <summary>Head node of the box map</summary>
    [FieldOffset(0x8)]
    [Source("std::map head of +0")]
    public nint BoxesHead;

    /// <summary>Number of occlusion boxes</summary>
    [FieldOffset(0x10)]
    [Source("std::map count of +0")]
    public long BoxCount;

    /// <summary>Map of the portals between boxes (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("std::map filled by AC3F20")]
    public nint Portals;

    /// <summary>Head node of the portal map</summary>
    [FieldOffset(0x20)]
    [Source("std::map head of +18")]
    public nint PortalsHead;

    /// <summary>Number of portals</summary>
    [FieldOffset(0x28)]
    [Source("std::map count of +18")]
    public long PortalCount;

    /// <summary>Map of the sound routes (allocator, head and count)</summary>
    [FieldOffset(0x30)]
    [Source("std::map filled by AC4140")]
    public nint Routes;

    /// <summary>Head node of the route map</summary>
    [FieldOffset(0x38)]
    [Source("std::map head of +30")]
    public nint RoutesHead;

    /// <summary>Number of sound routes</summary>
    [FieldOffset(0x40)]
    [Source("std::map count of +30")]
    public long RouteCount;

    /// <summary>Allocator of the list at BoxListHead</summary>
    [FieldOffset(0x48)]
    [Source("AC53A0 frees the nodes of the list with it")]
    public nint BoxListAllocator;

    /// <summary>Head node of a second list of occlusion boxes, apart from the map Boxes</summary>
    [FieldOffset(0x50)]
    [Source("AC60C0 takes a box out of it (node +10) before it deletes the box; AC53A0 empties it")]
    public nint BoxListHead;

    /// <summary>Number of boxes in that list</summary>
    [FieldOffset(0x58)]
    [Source("AC60C0 lowers it, AC53A0 clears it")]
    public long BoxListCount;

    /// <summary>Allocator of the list at PortalListHead</summary>
    [FieldOffset(0x60)]
    [Source("AC53A0 frees the nodes of the list with it")]
    public nint PortalListAllocator;

    /// <summary>Head node of a second list of portals, apart from the map Portals</summary>
    [FieldOffset(0x68)]
    [Source("AC7AF0 takes a portal out of it (node +10) before it deletes the portal; AC53A0 empties it")]
    public nint PortalListHead;

    /// <summary>Number of portals in that list</summary>
    [FieldOffset(0x70)]
    [Source("AC53A0 clears it")]
    public long PortalListCount;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x358)]
    public byte Unk_358;

    /// <summary>Debug: portal picked for the test of the sound routes</summary>
    [FieldOffset(0x14E0)]
    [Source("AC5ED0 stores its argument, AC60C0 clears it")]
    public nint TestPortal;

    /// <summary>Debug: start point of the test of the sound routes</summary>
    [FieldOffset(0x14F0)]
    [Source("AC5ED0 stores the player's position in it; AC60C0 draws a line from it to the player")]
    public Vector4 TestPosition;

    /// <summary>Debug: map block of the test point</summary>
    [FieldOffset(0x1500)]
    [Source("AC5ED0 takes it from the picked portal by AC9A60")]
    public int TestMapId;

    /// <summary>Debug: whether the test of the sound routes was started</summary>
    [FieldOffset(0x1504)]
    [Source("AC5ED0 sets it; AC60C0 skips the test when it is 0")]
    public bool IsTestActive;

    /// <summary>Debug: whether a test point is set</summary>
    [FieldOffset(0x1505)]
    [Source("AC5ED0 sets it, a pad button clears it; AC60C0 draws the test point while it is set")]
    public bool HasTestPoint;

    /// <summary>Debug: whether the test button was held in the last frame</summary>
    [FieldOffset(0x1506)]
    [Source("AC60C0 keeps the button state in it, so that one press counts once")]
    public bool WasTestButtonDown;
}
