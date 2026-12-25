using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODProxyTexProjectionOperator</summary>
[GameClass("GXSR::GXSLODProxyTexProjectionOperator", Vtable = 0x3F8EC68, Size = 0xCC30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC30)]
public unsafe struct GXSLODProxyTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("252D6B0 passes it to every creation")]
    public nint Allocator;

    /// <summary>vtable of an embedded GXSG::IGXSgSceneContext, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint IGXSgSceneContext;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x438)]
    public ulong Unk_438;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x508)]
    public ulong Unk_508;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x710)]
    public ulong Unk_710;

    /// <summary>vtable of an embedded GXBS::GXDrawItem, whose own fields aren't traced</summary>
    [FieldOffset(0xC660)]
    public nint GXDrawItem;

    [FieldOffset(0xC7C0)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    /// <summary>Textures of the stand-in shape being made.</summary>
    [FieldOffset(0xC810)]
    [Source("252D6B0 makes it from the formats at C818")]
    public GXSLODBillboardResource* Resource;

    [FieldOffset(0xC868)]
    [Source("252D6B0 creates it through 23A9660")]
    public nint DepthStencilState0;

    [FieldOffset(0xC870)]
    [Source("252D6B0 creates it through 23A9660")]
    public nint DepthStencilState1;

    [FieldOffset(0xC8B0)]
    [Source("allocator of the list JobItems")]
    public nint JobItemsAllocator;

    /// <summary>List of the models being drawn, 1C0h bytes each.</summary>
    [FieldOffset(0xC8B8)]
    [Source("252DED0 stores the items of a job here; 252E840 copies SourceItems here again and changes them for the drawing")]
    public nint JobItemsBegin;

    [FieldOffset(0xC8C0)]
    [Source("2529940")]
    public nint JobItemsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC8D0)]
    public ulong Unk_C8D0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC8D8)]
    public ulong Unk_C8D8;

    [FieldOffset(0xC920)]
    [Source("allocator of the list SourceItems")]
    public nint SourceItemsAllocator;

    /// <summary>List of the models of the job as they were given, 1C0h bytes each.</summary>
    [FieldOffset(0xC928)]
    [Source("252DED0 stores the same items here and in JobItems; 252E840 copies them back to JobItems before each drawing")]
    public nint SourceItemsBegin;

    /// <summary>Not named yet. Seen: sub GXSR::GXSLODProxyTexProjectionOperator+C928; set to 0.</summary>
    [FieldOffset(0xC930)]
    public ulong Unk_C930;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC940)]
    public ulong Unk_C940;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC948)]
    public ulong Unk_C948;

    /// <summary>Not named yet. Seen: addps GXSR::GXSLODProxyTexProjectionOperator+C970.</summary>
    [FieldOffset(0xC960)]
    public Vector4 Unk_C960;

    /// <summary>Not named yet. Seen: used in addps with GXSR::GXSLODProxyTexProjectionOperator+C960.</summary>
    [FieldOffset(0xC970)]
    public Vector4 Unk_C970;

    [FieldOffset(0xC990)]
    [Source("allocator of the list ImportedItems")]
    public nint ImportedItemsAllocator;

    /// <summary>List of the models as they were read, 1C0h bytes each.</summary>
    [FieldOffset(0xC998)]
    [Source("252E450 and 252E640 keep the items they read from the files here; 252EB70 goes through them")]
    public nint ImportedItemsBegin;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC9B0)]
    public ulong Unk_C9B0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC9B8)]
    public ulong Unk_C9B8;

    /// <summary>Not named yet. Seen: address passed as r8 to 252DDD0; address passed as rcx to 306E660; shr 20h.</summary>
    [FieldOffset(0xCA00)]
    public ulong Unk_CA00;

    /// <summary>Not named yet. Seen: set to 0.75f.</summary>
    [FieldOffset(0xCA08)]
    public float Unk_CA08;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xCB50)]
    public ulong Unk_CB50;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODProxyTexProjectionOperator+CB60; set to the result of 25332E0; is an index into a table.</summary>
    [FieldOffset(0xCB58)]
    public ulong Unk_CB58;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add the result of 25332E0); changed by a calculation with itself (add GXSR::GXSLODProxyTexProjectionOperator+CB60); passed as rcx to 2527580.</summary>
    [FieldOffset(0xCB60)]
    public ulong Unk_CB60;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0xCB78)]
    public nint GXTestVolume;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xCB8C)]
    public byte Unk_CB8C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xCB90)]
    public ulong Unk_CB90;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xCB98)]
    public ulong Unk_CB98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xCBB0)]
    public ulong Unk_CBB0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xCBB8)]
    public ulong Unk_CBB8;

    /// <summary>Not named yet. Seen: set to 6.</summary>
    [FieldOffset(0xCBD8)]
    public uint Unk_CBD8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xCBE0)]
    public ulong Unk_CBE0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xCBE8)]
    public ulong Unk_CBE8;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xCC20)]
    public ulong Unk_CC20;
}
