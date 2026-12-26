using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaRes. The files that the blocks of a map area share</summary>
[GameClass("NS_SPRJ::WorldAreaRes", Vtable = 0x29DB090, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct WorldAreaRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map area the files belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 819590 stores it")]
    public WorldAreaInfo* Info;

    /// <summary>Owner of all areas.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 819590 stores it")]
    public WorldRes* WorldRes;

    /// <summary>Number of map blocks in the area.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 819590 stores it")]
    public int BlockCount;

    /// <summary>The area's first entry in the WorldBlockRes array.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 819590 stores it")]
    public nint Blocks;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>State of the area's own files; 0 for not loaded, 6 when the blocks may load.</summary>
    [FieldOffset(0x2C)]
    [Source("8254F0 lets the blocks of the area load only while it is 6; 81A220 starts nothing new while it is 0 and loading is not allowed")]
    public int LoadState;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::WorldAreaRes+E0; passed as rdx to 819260; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: passed as rcx to 819260; set to NS_SPRJ::WorldAreaRes+D8; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x100)]
    public byte Unk_100;

    /// <summary>Not named yet. Seen: address passed as r8 to 25E1A80.</summary>
    [FieldOffset(0x101)]
    public byte Unk_101;
}
