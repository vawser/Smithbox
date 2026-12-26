using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSystemPropertiesImp. Reads the settings of the engine, such as Core.IO and Localize, and gives them their defaults</summary>
[GameClass("NS_SPRJ::SprjSystemPropertiesImp", Vtable = 0x2BC3A38, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjSystemPropertiesImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The table of settings by name</summary>
    [FieldOffset(0x8)]
    [Source("from the seed in 1182AE0; every reader and writer of a setting gets it, such as 1182D00 and 1187910")]
    public nint Properties;

    /// <summary>Allocator of the class</summary>
    [FieldOffset(0x10)]
    [Source("from the seed in 1182AE0")]
    public nint Allocator;

    /// <summary>Allocator of the folder the game runs from</summary>
    [FieldOffset(0x18)]
    [Source("1187FA0 copies the folder made by 119E3B0; 11834F0 uses it for Core.IO.Alias.dvdroot")]
    public nint GameFolderAllocator;

    /// <summary>The folder the game runs from, if GameFolderCapacity is 7; else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x20)]
    [Source("1187FA0 copies the folder made by 119E3B0; 11834F0 uses it for Core.IO.Alias.dvdroot")]
    public fixed byte GameFolderCharacters[16];

    /// <summary>Number of letters in the folder the game runs from</summary>
    [FieldOffset(0x30)]
    [Source("1187FA0 copies the folder made by 119E3B0; 11834F0 uses it for Core.IO.Alias.dvdroot")]
    public ulong GameFolderLength;

    /// <summary>Most letters the buffer of the folder the game runs from can hold; 7 while it is kept inside</summary>
    [FieldOffset(0x38)]
    [Source("1187FA0 copies the folder made by 119E3B0; 11834F0 uses it for Core.IO.Alias.dvdroot")]
    public ulong GameFolderCapacity;

    /// <summary>Not named yet. Seen: set to the result of virtual 10 of NS_SPRJ::SprjSystemPropertiesSeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to the result of 5521F0; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
