using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4ModelItem</summary>
[GameClass("NS_SPRJ::SprjFD4ModelItem", Vtable = 0x2B58070, Size = 0x490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct SprjFD4ModelItem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSFD4ModelItemAttachSystem CSFD4ModelItemAttachSystem;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjFD4ModelItem+50; points to an object: reads its +490 (UInt64); points to an object: reads its +418 (UInt64).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of NS_SPRJ::SprjFD4FlverModelData; add 500h.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with argument rdx; passed as rcx to F1A280; set through F61700 to NS_SPRJ::SprjModelIns+18 DispEntity, by E88E00 sets up or destroys NS_SPRJ::SprjModelIns.</summary>
    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x3E0)]
    public byte Unk_3E0;

    /// <summary>Not named yet. Seen: set to argument rdx; set to 0.</summary>
    [FieldOffset(0x3E2)]
    public byte Unk_3E2;

    [FieldOffset(0x3E3)]
    public byte Unk_3E3;

    /// <summary>Not named yet. Seen: set to a calculation with argument r8; set to the result of F56720; copied to another object.</summary>
    [FieldOffset(0x3E4)]
    public uint Unk_3E4;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +70 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x3E8)]
    public ulong Unk_3E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to F36AD0.</summary>
    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    /// <summary>Points to a NS_SPRJ::SprjFD4LocationMdlDmypolyModifier</summary>
    [FieldOffset(0x3F8)]
    public nint LocationMdlDmypolyModifier;

    /// <summary>Points to a NS_SPRJ::SprjFD4LocationGxModelMatricesAndAabbExporter</summary>
    [FieldOffset(0x400)]
    public nint LocationGxModelMatricesAndAabbExporter;

    /// <summary>Not named yet. Seen: set to the result of 107AF10; set to the result of 107ADA0; compared with 0.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x410)]
    public ulong Unk_410;

    /// <summary>Not named yet. Seen: points to an object: reads its +60 (Packed128_Float32); points to an object: reads its +80 (Packed128_Float32); points to an object: reads its +A0 (Packed128_Float32).</summary>
    [FieldOffset(0x418)]
    public ulong Unk_418;

    /// <summary>Not named yet. Seen: copied to another object; tested for 0; set to 0.</summary>
    [FieldOffset(0x420)]
    public ulong Unk_420;

    /// <summary>Not named yet. Seen: set to the result of 3E7C80; compared with -1; is an index into a table.</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>Not named yet. Seen: set to the result of 107AE20; points to an object: reads its +8 (UInt64); passed as rdx to 1D6780.</summary>
    [FieldOffset(0x430)]
    public ulong Unk_430;

    /// <summary>Not named yet. Seen: points to an object: reads its +91 (UInt8); points to an object: reads its +38 (UInt64); tested for 0.</summary>
    [FieldOffset(0x438)]
    public ulong Unk_438;

    /// <summary>Not named yet. Seen: passed as xmm0 to virtual 58 of NS_SPRJ::SprjFD4ModelItem; copied to another object.</summary>
    [FieldOffset(0x440)]
    public Vector4 Unk_440;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (bts NS_SPRJ::SprjFD4ModelItem+455); bts NS_SPRJ::SprjFD4ModelItem+455; set to 0.</summary>
    [FieldOffset(0x454)]
    public byte Unk_454;

    /// <summary>Not named yet. Seen: used in bts with NS_SPRJ::SprjFD4ModelItem+454.</summary>
    [FieldOffset(0x455)]
    public byte Unk_455;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x456)]
    public byte Unk_456;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x458)]
    public ulong Unk_458;

    /// <summary>Not named yet. Seen: returned by F62510 virtual NS_SPRJ::SprjFD4ModelItem[40]; set to 0.</summary>
    [FieldOffset(0x460)]
    public ulong Unk_460;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x478)]
    public ulong Unk_478;
}
