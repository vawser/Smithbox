using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ScaleformTexRepositoryImp. Menu textures and images by name, shared by all Scaleform menus</summary>
[GameClass("CS::ScaleformTexRepositoryImp", Vtable = 0x2BBD9C0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Scaleform texture manager that makes the textures</summary>
    [FieldOffset(0x78)]
    [Source("set by the Scaleform loader (D7B650), textures are made and freed through it")]
    public nint TextureManager;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Menu textures by name, a tree</summary>
    [FieldOffset(0x88)]
    [Source("tree head searched by name (D670D0)")]
    public nint Textures;

    /// <summary>Number of entries in Textures</summary>
    [FieldOffset(0x90)]
    [Source("size of that tree")]
    public ulong TextureCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Parts of the menu textures by name, as listed in the texture layout files, a tree</summary>
    [FieldOffset(0xA0)]
    [Source("D67C90 fills it from the SubTexture entries of a TextureAtlas file; D675A0 looks up an image by name and returns its size")]
    public nint SubImages;

    /// <summary>Number of entries in SubImages</summary>
    [FieldOffset(0xA8)]
    [Source("D67080 sets it to 0 as it empties SubImages; D64BA0 adds one for each new entry")]
    public ulong SubImageCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Menu images by name, such as item icons, a tree</summary>
    [FieldOffset(0xB8)]
    [Source("tree head searched by name for icon images (D672F0)")]
    public nint Images;

    /// <summary>Number of entries in Images</summary>
    [FieldOffset(0xC0)]
    [Source("size of that tree")]
    public ulong ImageCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D6B3E0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: set to the result of D68380; points to an object: reads its +0 (UInt64); passed as r9 to D6B3E0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;
}
