using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ScaleformTexRepositoryImp. Menu textures and images by name, shared by all Scaleform menus</summary>
[GameClass("NS_SPRJ::ScaleformTexRepositoryImp", Vtable = 0x2B9D730, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Menu textures by name, a tree</summary>
    [FieldOffset(0x70)]
    [Source("tree head searched by name (10DE090)")]
    public nint Textures;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Parts of the menu textures by name, as listed in the texture layout files, a tree</summary>
    [FieldOffset(0x88)]
    [Source("10DFAC0 fills it from the SubTexture entries of a TextureAtlas file; 10DE750 looks up an image by name and returns its size")]
    public nint SubImages;

    /// <summary>Number of entries in SubImages</summary>
    [FieldOffset(0x90)]
    [Source("10DE040 sets it to 0 as it empties SubImages")]
    public ulong SubImageCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: set to the result of 10E0F80; compared with the result of 10DCA60; compared with argument r9.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
