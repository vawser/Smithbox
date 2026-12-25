using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldSoundManImp points to at 0x2888. It has no vtable, so the game doesn't tell its name. Keeps the rooms and portals that the map gives to Wwise, so that walls and doorways change the sound</summary>
[GameClass("CS::WorldSoundManImp+2888")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct SoundRoomMan
{
    /// <summary>Map of the rooms (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("std::map {allocator, head, count}; 12415D0 adds an object of 160h bytes per box region of the map")]
    public nint Rooms;

    /// <summary>Head node of the room map</summary>
    [FieldOffset(0x8)]
    [Source("1242F40 walks the map from it and updates each room")]
    public nint RoomsHead;

    /// <summary>Number of rooms</summary>
    [FieldOffset(0x10)]
    [Source("count of the map at +0, cleared by 1240AB0")]
    public long RoomCount;

    /// <summary>Map of the portals between rooms (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("std::map {allocator, head, count}; 1241490 adds an object named \"Portal_box%04d\" per portal region")]
    public nint Portals;

    /// <summary>Head node of the portal map</summary>
    [FieldOffset(0x20)]
    [Source("1242F40 walks the map from it and drops the portals that ended")]
    public nint PortalsHead;

    /// <summary>Number of portals</summary>
    [FieldOffset(0x28)]
    [Source("count of the map at +18, cleared by 1240AB0")]
    public long PortalCount;

    /// <summary>Room named "RuntimeRoom" that follows the player and gets its reflecting walls from the surroundings; 0 = off</summary>
    [FieldOffset(0x30)]
    [Source("1240AB0 makes it when Game.Sound.RuntimeReflectWallGenerate.Enable is on; 1242F40 moves it to the player")]
    public nint RuntimeRoom;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x38)]
    public byte Unk_38;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xC0)]
    public nint DLNonCopyable;

    [FieldOffset(0x100)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
