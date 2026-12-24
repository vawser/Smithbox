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

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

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

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;
}
