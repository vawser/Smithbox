using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFileRepository. Holds every file that is loaded or being loaded</summary>
[GameClass("NS_SPRJ::CSFileRepository", Vtable = 0x2994790, Size = 0x248)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x248)]
public unsafe struct CSFileRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of entries in FileBuckets</summary>
    [FieldOffset(0x84)]
    [Source("25FA800 sets up a file table at 68 and stores the number its settings give at 1C of it")]
    public int FileBucketCount;

    /// <summary>The files by the hash of their name</summary>
    [FieldOffset(0x88)]
    [Source("25FA800 makes it with 8 bytes for each bucket at 20 of the table at 68; 25EDC60 looks a file up in that table")]
    public nint FileBuckets;

    /// <summary>Number of entries in SecondFileBuckets</summary>
    [FieldOffset(0xAC)]
    [Source("25FA800 sets up a second table at 90 and stores the number its settings give at 1C of it")]
    public int SecondFileBucketCount;

    /// <summary>The files with that flag, by the hash of their name</summary>
    [FieldOffset(0xB0)]
    [Source("25FA800 makes it at 20 of the table at 90; 25EDC60 uses that table for files whose bit 2 at 7A is set")]
    public nint SecondFileBuckets;

    /// <summary>Not named yet. Seen: set to the result of virtual 68 of NS_SPRJ::CSFileRepositorySeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: set to the result of 4E6890; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Pointers to the five queues of files that are not finished</summary>
    [FieldOffset(0xD0)]
    [Source("constructor 25EED20 makes five queues of 50h bytes; the update 25EDF40 goes through them")]
    public fixed ulong WorkQueues[5];

    /// <summary>Number of updates so far</summary>
    [FieldOffset(0x120)]
    [Source("the update 25EDF40 raises it at its start; constructor 25EED20 clears it")]
    public uint UpdateCount;

    /// <summary>Number of entries in ThirdFileBuckets</summary>
    [FieldOffset(0x1A4)]
    [Source("25FA800 sets up a third table at 188 and stores the number its settings give at 1C of it")]
    public int ThirdFileBucketCount;

    /// <summary>A third table of the same kind, by the hash of a name; what is kept in it is not known</summary>
    [FieldOffset(0x1A8)]
    [Source("25FA800 makes it with 8 bytes for each bucket at 20 of the table at 188")]
    public nint ThirdFileBuckets;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: set to the result of virtual 98 of NS_SPRJ::CSFileRepositorySeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: set to the result of 4E6840; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Debug menu entry</summary>
    [FieldOffset(0x208)]
    [Source("6E24D0 makes the menu FILE REPOSITORY; 6E37C0 removes it")]
    public nint DebugMenuNode;

    /// <summary>Debug menu entry of all queues together</summary>
    [FieldOffset(0x210)]
    [Source("6E24D0 makes the menu MIX under DebugMenuNode; 6E37C0 removes it")]
    public nint MixMenuNode;

    /// <summary>Debug menu entries of the five queues</summary>
    [FieldOffset(0x218)]
    [Source("6E24D0 makes the menus STREAM0 to STREAM4; 6E37C0 removes them")]
    public fixed ulong StreamMenuNodes[5];
}
