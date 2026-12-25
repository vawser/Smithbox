using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ScaleformTexRepositoryImp. Menu textures and images by name, shared by all Scaleform menus</summary>
[GameClass("CS::ScaleformTexRepositoryImp", Vtable = 0x3B03AE8, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Scaleform texture manager that makes the textures</summary>
    [FieldOffset(0x78)]
    [Source("set by the Scaleform loader (1606450), textures are made and freed through it")]
    public nint TextureManager;

    /// <summary>Menu textures by name, a tree</summary>
    [FieldOffset(0x88)]
    [Source("tree head searched by name (15E05B0)")]
    public nint Textures;

    /// <summary>Number of entries in Textures</summary>
    [FieldOffset(0x90)]
    [Source("the destructor 15DFD20 reports it as the number of CSTextureImage that weren't released")]
    public ulong TextureCount;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: compared with argument r9; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
