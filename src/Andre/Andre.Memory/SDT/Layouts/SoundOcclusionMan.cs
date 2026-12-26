using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::WorldSoundManImp points to at 0x1210. It has no vtable, so the game doesn't tell its name. Keeps the sound occlusion boxes, the portals between them and the routes sound takes through them</summary>
[GameClass("NS_SPRJ::WorldSoundManImp+1210")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B7)]
public unsafe struct SoundOcclusionMan
{
    /// <summary>Map of the occlusion boxes (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("std::map; EDA9F0 adds a CSSoundOcclusionRegion for each point of MSB type 20 (14 hex)")]
    public nint Boxes;

    /// <summary>Head node of the box map</summary>
    [FieldOffset(0x8)]
    [Source("std::map head of +0; EDC5A0 walks it and removes the boxes of unloaded blocks")]
    public nint BoxesHead;

    /// <summary>Number of occlusion boxes</summary>
    [FieldOffset(0x10)]
    [Source("std::map count of +0")]
    public long BoxCount;

    /// <summary>Map of the portals between boxes (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("std::map; EDA8F0 adds a CSSoundOcclusionPortal for each point of MSB type 21 (15 hex)")]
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
    [Source("std::map; EDAAF0 adds a CSSoundOcclusionRoute for each MSB route of type 3 and 4")]
    public nint Routes;

    /// <summary>Head node of the route map</summary>
    [FieldOffset(0x38)]
    [Source("std::map head of +30")]
    public nint RoutesHead;

    /// <summary>Number of sound routes</summary>
    [FieldOffset(0x40)]
    [Source("std::map count of +30")]
    public long RouteCount;

    /// <summary>Map of the occlusion boards, flat shapes that muffle sound (allocator, head and count)</summary>
    [FieldOffset(0x48)]
    [Source("std::map; EDA7F0 adds a CSSoundOcclusionBoard for each point of MSB type 24 (18 hex)")]
    public nint Boards;

    /// <summary>Head node of the board map</summary>
    [FieldOffset(0x50)]
    [Source("std::map head of +48")]
    public nint BoardsHead;

    /// <summary>Number of occlusion boards</summary>
    [FieldOffset(0x58)]
    [Source("std::map count of +48")]
    public long BoardCount;

    /// <summary>Debug: menu of the sound occlusion</summary>
    [FieldOffset(0x60)]
    [Source("EDB570 creates the menu SoundOcclusion")]
    public nint DebugMenu;

    /// <summary>Debug: menu with the list of portals</summary>
    [FieldOffset(0x68)]
    [Source("EDB570 creates it; EE3590 adds an entry for each portal")]
    public nint DebugPortalMenu;

    [FieldOffset(0x70)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    /// <summary>Not named yet. Seen: passed as rcx to 25E2890.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Debug: ID given to the occlusion box the menu makes</summary>
    [FieldOffset(0x288)]
    [Source("menu number \"作成ボックスID\" (created box ID) in EDB570")]
    public int DebugBoxId;

    /// <summary>Debug: portal the new sound route starts at, 0 = a new one at RouteStartPosition</summary>
    [FieldOffset(0x290)]
    [Source("EDC410 stores the portal picked in the portal menu (EE3570), or 0 to start at the player; EDE200 makes the route from it, and EDC5A0 passes the route's end portal to EDC410 as the next start")]
    public nint RouteStartPortal;

    /// <summary>Debug: place the new sound route starts at</summary>
    [FieldOffset(0x2A0)]
    [Source("EDC410 stores the portal's or the player's position in it; EDE200 makes the parent portal there")]
    public Vector4 RouteStartPosition;

    /// <summary>Debug: map block the new sound route starts in</summary>
    [FieldOffset(0x2B0)]
    [Source("EDC410 takes it from the picked portal by EE31B0 or from the player's block; EDE200 uses it")]
    public int RouteStartMapId;

    /// <summary>Debug: whether sound routes can be made with the controller</summary>
    [FieldOffset(0x2B4)]
    [Source("menu switch CreateRouteMode in EDB570; EDC5A0 does nothing with the buttons while it is 0")]
    public bool IsCreateRouteMode;

    /// <summary>Debug: whether the start of the new sound route is set</summary>
    [FieldOffset(0x2B5)]
    [Source("EDC410 sets it; the next press of the place button in EDC5A0 makes the route with EDE200; the reset button clears it")]
    public bool HasRouteStart;

    /// <summary>Debug: whether the button that sets the start and the end was held in the last frame</summary>
    [FieldOffset(0x2B6)]
    [Source("EDC5A0 keeps the button state in it, so that one press counts once")]
    public bool WasRouteButtonDown;
}
