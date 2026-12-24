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

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x358)]
    public byte Unk_358;

    [FieldOffset(0x14E0)]
    public ulong Unk_14E0;

    [FieldOffset(0x1504)]
    public ushort Unk_1504;

    [FieldOffset(0x1506)]
    public byte Unk_1506;
}
