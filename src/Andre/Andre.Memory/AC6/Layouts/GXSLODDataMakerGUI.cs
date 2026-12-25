using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODDataMakerGUI. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMakerGUI")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C0)]
public unsafe struct GXSLODDataMakerGUI
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The maker this panel controls.</summary>
    [FieldOffset(0x18)]
    [Source("2557C20 stores its second argument; 2565000 calls its functions")]
    public GXSLODDataMaker* Owner;

    /// <summary>Which kind of billboard is made.</summary>
    [FieldOffset(0x20)]
    [Source("2565000: 0 makes GXSLODLookCamera meta data, 1 and 2 cross meta data; 2563C10 picks the shaders from it")]
    public int BillboardType;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x2C)]
    [Source("2565000 passes it on to become the angle step of the meta data; default 90; 2562450 makes it divide 360 evenly, or 90 for type 0")]
    public int AngleStep;

    /// <summary>Width and height of one capture in the second texture, in pixels.</summary>
    [FieldOffset(0x38)]
    [Source("2565000 passes it for types 1 and 2; 22F4DB0 multiplies the tile grid by it for the second texture layout; default 128")]
    public int SecondTileSize;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x3C)]
    [Source("2565000 passes it; 256CDE0 and 256AD30 store it as the tile size; default 128")]
    public int TileSize;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: address passed as rdx to 2550A10; address passed as rdx to 25488C0; passed as rdx to 22F48B0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Room in the update shader's name.</summary>
    [FieldOffset(0xD0)]
    [Source("set to 7 by 2554480; 2563C10 compares it with 8 to find the text")]
    public ulong UpdateShaderNameCapacity;

    /// <summary>0 debug shaders, 1 normal shaders.</summary>
    [FieldOffset(0xE4)]
    [Source("2563C10: 1 picks the normal shaders, 0 those whose names start with Debug")]
    public int ShaderMode;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 13ABBE0; passed as rcx to 290DE0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x1E8)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 13ABBE0; passed as rcx to 290DE0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x460)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_460;

    [FieldOffset(0x490)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_490;

    [FieldOffset(0x4C0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_4C0;

    [FieldOffset(0x4F0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_4F0;

    [FieldOffset(0x520)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_520;

    [FieldOffset(0x5D0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_5D0;

    [FieldOffset(0x600)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_600;

    [FieldOffset(0x630)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_630;

    [FieldOffset(0x660)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_660;

    [FieldOffset(0x690)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_690;
}
