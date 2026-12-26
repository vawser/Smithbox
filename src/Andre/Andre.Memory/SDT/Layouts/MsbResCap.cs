using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MsbResCap. A loaded map file (.msb) with lists of its entries by type</summary>
[GameClass("NS_SPRJ::MsbResCap", Vtable = 0x2B92068, Size = 0xC00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC00)]
public unsafe struct MsbResCap
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Start of the map file.</summary>
    [FieldOffset(0x68)]
    [Source("10957C0 copies the first 16 bytes of the file; assertion m_msbTop")]
    public nint Header;

    /// <summary>The file's models: version, count, name, then the entries.</summary>
    [FieldOffset(0x70)]
    [Source("10957C0 stores the section MODEL_PARAM_ST")]
    public nint Models;

    /// <summary>The file's events.</summary>
    [FieldOffset(0x78)]
    [Source("10957C0 stores the section EVENT_PARAM_ST")]
    public nint Events;

    /// <summary>The file's points and regions.</summary>
    [FieldOffset(0x80)]
    [Source("10957C0 stores the section POINT_PARAM_ST")]
    public nint Points;

    /// <summary>The file's parts.</summary>
    [FieldOffset(0x88)]
    [Source("10957C0 stores the section PARTS_PARAM_ST")]
    public nint Parts;

    /// <summary>The file's layers.</summary>
    [FieldOffset(0x90)]
    [Source("10957C0 stores the section LAYER_PARAM_ST")]
    public nint Layers;

    /// <summary>The file's routes.</summary>
    [FieldOffset(0x98)]
    [Source("10957C0 stores the section ROUTE_PARAM_ST")]
    public nint Routes;

    /// <summary>Tree that finds parts by place.</summary>
    [FieldOffset(0xA0)]
    [Source("10957C0 stores the section MAPSTUDIO_TREE_ST")]
    public nint Tree;

    /// <summary>Saved bone poses of parts.</summary>
    [FieldOffset(0xA8)]
    [Source("10957C0 stores the section MAPSTUDIO_PARTS_POSE_ST")]
    public nint PartsPoses;

    /// <summary>Names of the bones in the poses.</summary>
    [FieldOffset(0xB0)]
    [Source("10957C0 stores the section MAPSTUDIO_BONE_NAME_STRING")]
    public nint BoneNames;

    /// <summary>Number of treasures.</summary>
    [FieldOffset(0x188)]
    [Source("10957C0 counts the events by type, this is type 4")]
    public int TreasureCount;

    /// <summary>Array of pointers to the treasures.</summary>
    [FieldOffset(0x190)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint Treasures;

    /// <summary>Number of enemy generators.</summary>
    [FieldOffset(0x198)]
    [Source("10957C0 counts the events by type, this is type 5")]
    public int GeneratorCount;

    /// <summary>Array of pointers to the enemy generators.</summary>
    [FieldOffset(0x1A0)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint Generators;

    /// <summary>Number of object acts.</summary>
    [FieldOffset(0x1B8)]
    [Source("10957C0 counts the events by type, this is type 7")]
    public int ObjActEventCount;

    /// <summary>Array of pointers to the object acts.</summary>
    [FieldOffset(0x1C0)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint ObjActEvents;

    /// <summary>Number of map offsets.</summary>
    [FieldOffset(0x1D8)]
    [Source("10957C0 counts the events by type, this is type 9")]
    public int MapOffsetCount;

    /// <summary>Array of pointers to the map offsets.</summary>
    [FieldOffset(0x1E0)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint MapOffsets;

    /// <summary>Number of patrol routes.</summary>
    [FieldOffset(0x228)]
    [Source("10957C0 counts the events by type, this is type 14")]
    public int PatrolRouteCount;

    /// <summary>Array of pointers to the patrol routes.</summary>
    [FieldOffset(0x230)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint PatrolRoutes;

    /// <summary>Number of enemy groups.</summary>
    [FieldOffset(0x238)]
    [Source("10957C0 counts the events by type, this is type 15")]
    public int PlatoonCount;

    /// <summary>Array of pointers to the enemy groups.</summary>
    [FieldOffset(0x240)]
    [Source("10957C0 stores the place of the first of them in the list")]
    public nint Platoons;

    /// <summary>Number of map pieces.</summary>
    [FieldOffset(0x488)]
    [Source("10957C0 counts the parts by type, this is type 0")]
    public int MapPieceCount;

    /// <summary>Number of the first map piece among all parts.</summary>
    [FieldOffset(0x48C)]
    [Source("10957C0 stores the number of the first part of type 0 it meets; 1095110 returns it by type, 10951D0 takes it off a part number to get the number within the type")]
    public int FirstMapPieceIndex;

    /// <summary>Array of pointers to the map pieces.</summary>
    [FieldOffset(0x490)]
    [Source("10957C0 stores the place of the first part of type 0 in the list")]
    public nint MapPieces;

    /// <summary>Number of objects.</summary>
    [FieldOffset(0x498)]
    [Source("10957C0 counts the parts by type, this is type 1")]
    public int ObjectCount;

    /// <summary>Array of pointers to the objects.</summary>
    [FieldOffset(0x4A0)]
    [Source("10957C0 stores the place of the first part of type 1 in the list")]
    public nint Objects;

    /// <summary>Number of enemies.</summary>
    [FieldOffset(0x4A8)]
    [Source("10957C0 counts the parts by type, this is type 2")]
    public int EnemyCount;

    /// <summary>Array of pointers to the enemies.</summary>
    [FieldOffset(0x4B0)]
    [Source("10957C0 stores the place of the first part of type 2 in the list")]
    public nint Enemies;

    /// <summary>Number of player starting places.</summary>
    [FieldOffset(0x4C8)]
    [Source("10957C0 counts the parts by type, this is type 4")]
    public int PlayerCount;

    /// <summary>Array of pointers to the player starting places.</summary>
    [FieldOffset(0x4D0)]
    [Source("10957C0 stores the place of the first part of type 4 in the list")]
    public nint Players;

    /// <summary>Number of collisions.</summary>
    [FieldOffset(0x4D8)]
    [Source("10957C0 counts the parts by type, this is type 5")]
    public int CollisionCount;

    /// <summary>Array of pointers to the collisions.</summary>
    [FieldOffset(0x4E0)]
    [Source("10957C0 stores the place of the first part of type 5 in the list")]
    public nint Collisions;

    /// <summary>Number of dummy objects; they are not placed like the parts in Objects.</summary>
    [FieldOffset(0x518)]
    [Source("10957C0 counts the parts by type, this is type 9")]
    public int DummyObjectCount;

    /// <summary>Array of pointers to the dummy objects.</summary>
    [FieldOffset(0x520)]
    [Source("10957C0 stores the place of the first part of type 9 in the list")]
    public nint DummyObjects;

    /// <summary>Number of dummy enemies; they are not placed like the parts in Enemies.</summary>
    [FieldOffset(0x528)]
    [Source("10957C0 counts the parts by type, this is type 10")]
    public int DummyEnemyCount;

    /// <summary>Array of pointers to the dummy enemies.</summary>
    [FieldOffset(0x530)]
    [Source("10957C0 stores the place of the first part of type 10 in the list")]
    public nint DummyEnemies;

    /// <summary>Number of collisions that lead to another map.</summary>
    [FieldOffset(0x538)]
    [Source("10957C0 counts the parts by type, this is type 11")]
    public int ConnectCollisionCount;

    /// <summary>Array of pointers to these collisions.</summary>
    [FieldOffset(0x540)]
    [Source("10957C0 stores the place of the first part of type 11 in the list")]
    public nint ConnectCollisions;

    /// <summary>Bone poses of the parts, ready for use.</summary>
    [FieldOffset(0x608)]
    [Source("10957C0 makes one entry of 16 bytes for each saved pose with 10937F0; 1095190 looks them up")]
    public nint PoseEntries;

    /// <summary>One number for each point.</summary>
    [FieldOffset(0x610)]
    [Source("10957C0 reads the three digits behind _Point at the end of a name; -1 for other names")]
    public nint PointNumbers;

    /// <summary>Finds parts by name.</summary>
    [FieldOffset(0x668)]
    [Source("10957C0 makes it with 10A8DD0; assertion m_msbPartsFinder")]
    public nint PartsFinder;

    /// <summary>Place of the whole map in the world.</summary>
    [FieldOffset(0x670)]
    [Source("10957C0 makes it from position and turn of the first event of type 9, the map offset")]
    public Matrix4x4 OffsetMatrix;

    /// <summary>The opposite of OffsetMatrix.</summary>
    [FieldOffset(0x6B0)]
    [Source("10957C0 inverts OffsetMatrix with 18CD80")]
    public Matrix4x4 InverseOffsetMatrix;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x838)]
    public ulong Unk_838;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x840)]
    public ulong Unk_840;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x848)]
    public ulong Unk_848;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x850)]
    public ulong Unk_850;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x858)]
    public ulong Unk_858;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x860)]
    public ulong Unk_860;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x878)]
    public ulong Unk_878;

    /// <summary>Start of the pointers to points the game added itself.</summary>
    [FieldOffset(0x880)]
    [Source("assertion m_runtimePointList in 1095200")]
    public nint RuntimePoints;

    /// <summary>End of the pointers.</summary>
    [FieldOffset(0x888)]
    [Source("1095200 takes the number of points from it")]
    public nint RuntimePointsEnd;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x890)]
    public ulong Unk_890;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x898)]
    public ulong Unk_898;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::MsbResCap+8A8; set to the result of 1098780; passed as r9 to 237A230.</summary>
    [FieldOffset(0x8A0)]
    public ulong Unk_8A0;

    /// <summary>Not named yet. Seen: set to the result of 1094380; set to the result of 1098780; passed as r8 to 1094380.</summary>
    [FieldOffset(0x8A8)]
    public ulong Unk_8A8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x8B0)]
    public ulong Unk_8B0;
}
