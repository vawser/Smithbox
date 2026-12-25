using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMakerGUI</summary>
[GameClass("GXSR::GXSLODDataMakerGUI", Vtable = 0x305C860, Size = 0x670)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x670)]
public unsafe struct GXSLODDataMakerGUI
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The maker this panel controls.</summary>
    [FieldOffset(0x18)]
    [Source("1C768A0 stores its second argument; 1C77B30 calls its functions")]
    public GXSLODDataMaker* Owner;

    /// <summary>Which kind of billboard is made.</summary>
    [FieldOffset(0x20)]
    [Source("1C77B30: 0 makes GXSLODLookCamera meta data, 1 and 2 cross meta data; 1C77970 picks the shaders from it")]
    public int BillboardType;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x2C)]
    [Source("1C77B30 passes it on to become the angle step of the meta data; default 90; 1C77760 makes it divide 360 evenly")]
    public int AngleStep;

    /// <summary>Width and height of one capture in the second texture, in pixels.</summary>
    [FieldOffset(0x38)]
    [Source("1C77B30 passes it; 1B5A7C0 multiplies the tile grid by it for the second texture layout; default 128")]
    public int ProxyTileSize;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x3C)]
    [Source("1C77B30 passes it; 1C7B0C0 and 1C7AF90 store it as the tile size; default 128")]
    public int TileSize;

    /// <summary>Not named yet. Seen: set to 5.</summary>
    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 120390.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: address passed as rdx to 1C6CB40; address passed as rdx to 1C73580; address passed as rdx to 1B5A5F0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Room in the update shader's name.</summary>
    [FieldOffset(0xD0)]
    [Source("set to 7 by 1C76730; 1C77970 compares it with 8 to find the text")]
    public ulong UpdateShaderNameCapacity;

    /// <summary>Whether debug or normal shaders are used.</summary>
    [FieldOffset(0xE4)]
    [Source("1C77970: 0 picks the Debug_ shaders, 1 the normal ones; 1B5A5D0 passes it on to the texture updater")]
    public int ShaderMode;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 19E9960; passed as rcx to 13B4E0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 120390.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>vtable of an embedded std::_Func_impl&lt;&lt;lambda_520b6238ef502476d09f9066eddf811e&gt;,std::allocator&lt;int&gt;,void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x128)]
    public nint Func_impl_lambda_520b6238ef502476d09f9066eddf811e_allocator_int_void;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x1B0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 19E9960; passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>vtable of an embedded std::_Func_impl&lt;&lt;lambda_21ea35db6b5d7835199d5eda6c6fdc96&gt;,std::allocator&lt;int&gt;,void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x300)]
    public nint Func_impl_lambda_21ea35db6b5d7835199d5eda6c6fdc96_allocator_int_void;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;

    /// <summary>vtable of an embedded std::_Func_impl&lt;&lt;lambda_0f9c5afe5dbd42c7d1303ae6c3b163c4&gt;,std::allocator&lt;int&gt;,void&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x340)]
    public nint Func_impl_lambda_0f9c5afe5dbd42c7d1303ae6c3b163c4_allocator_int_void;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x378)]
    public ulong Unk_378;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    [FieldOffset(0x3F0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_3F0;

    [FieldOffset(0x420)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_420;

    [FieldOffset(0x450)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_450;

    [FieldOffset(0x480)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_480;

    [FieldOffset(0x4B0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_4B0;

    [FieldOffset(0x540)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_540;

    [FieldOffset(0x570)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_570;

    [FieldOffset(0x5A0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_5A0;

    [FieldOffset(0x5D0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_5D0;

    [FieldOffset(0x600)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_600;
}
