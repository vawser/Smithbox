using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::TexRepositoryImp. Holds the loaded textures</summary>
[GameClass("NS_SPRJ::TexRepositoryImp", Vtable = 0x2B5D0F0, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table of textures</summary>
    [FieldOffset(0x84)]
    [Source("F74740 constructs the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the textures by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("F74740 constructs the table at 68 with 25FA800; 25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Order of the texture list in the debug menu now</summary>
    [FieldOffset(0x90)]
    [Source("F75BB0 copies ListOrderChoice to it and sorts again when they differ")]
    public int ListOrder;

    /// <summary>Order chosen for the texture list in the debug menu</summary>
    [FieldOffset(0x94)]
    [Source("debug menu text 並び替え in F774C0")]
    public int ListOrderChoice;

    /// <summary>True while the debug menu lists textures that are not loaded as well</summary>
    [FieldOffset(0x98)]
    [Source("F75BB0 copies IsShowingUnloadedChoice to it when they differ")]
    public bool IsShowingUnloaded;

    /// <summary>True to list textures that are not loaded as well</summary>
    [FieldOffset(0x99)]
    [Source("debug menu text 読み込まれていないテクスチャの表示 in F774C0; set by F74740")]
    public bool IsShowingUnloadedChoice;

    /// <summary>False leaves shininess textures out when textures are loaded</summary>
    [FieldOffset(0x9A)]
    [Source("debug menu text シャイニネステクスチャの読み込み in F774C0; F75EE0 tests it; set by F74740")]
    public bool IsLoadingShininess;
}
