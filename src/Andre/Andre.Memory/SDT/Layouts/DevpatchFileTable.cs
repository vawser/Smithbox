using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFileImp points to at 0x20. It has no vtable, so the game doesn't tell its name. Table of the files that a patch folder replaces</summary>
[GameClass("NS_SPRJ::SprjFileImp+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct DevpatchFileTable
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of NS_SPRJ::SprjFileImp+20.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number of buckets of the table of replaced files</summary>
    [FieldOffset(0x84)]
    [Source("25F7900 makes the table with 37 buckets")]
    public uint FileBucketCount;

    /// <summary>Table of the replaced files by name</summary>
    [FieldOffset(0x88)]
    [Source("25F76B0 finds a file through the bucket of its name and adds it")]
    public nint FileBuckets;

    /// <summary>Allocator for paths while the folders are read</summary>
    [FieldOffset(0x90)]
    [Source("25F7900 takes it from the settings, or the base allocator; 25F72B0 makes its paths with it")]
    public nint WorkAllocator;
}
