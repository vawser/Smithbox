using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODProxyTexProjectionOperator</summary>
[GameClass("GXSR::GXSLODProxyTexProjectionOperator", Vtable = 0x303BAC0, Size = 0xC970)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC970)]
public unsafe struct GXSLODProxyTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1B6C570 passes it to every creation")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXSceneContext GXSceneContext;

    [FieldOffset(0xC4D0)]
    public GXSLODBillboardTexParamUpdater GXSLODBillboardTexParamUpdater;

    [FieldOffset(0xC600)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    [FieldOffset(0xC650)]
    public GXSLODBillboardResource* GXSLODBillboardResource_C650;

    [FieldOffset(0xC668)]
    [Source("list allocator, passed with the layout by 1B6C570")]
    public nint TextureFormatsAllocator;

    /// <summary>List of the formats of the stand-in's textures.</summary>
    [FieldOffset(0xC670)]
    [Source("1B6CFE0 writes format 28 for each entry")]
    public nint TextureFormatsBegin;

    [FieldOffset(0xC678)]
    [Source("1B6CFE0 adds at the end")]
    public nint TextureFormatsEnd;

    [FieldOffset(0xC680)]
    [Source("1B6CFE0 grows the list when it is reached")]
    public nint TextureFormatsCapacityEnd;

    [FieldOffset(0xC688)]
    [Source("1B6C570 creates it through 19F24D0")]
    public nint DepthStencilState0;

    [FieldOffset(0xC690)]
    [Source("1B6C570 creates it through 19F24D0")]
    public nint DepthStencilState1;

    [FieldOffset(0xC6C0)]
    [Source("list allocator of the current job")]
    public nint JobItemsAllocator;

    /// <summary>List of the models being drawn, 1C0h bytes each.</summary>
    [FieldOffset(0xC6C8)]
    [Source("1B6CD70 copies the wanted job's items here through 1B6B340")]
    public nint JobItemsBegin;

    [FieldOffset(0xC6D0)]
    [Source("1B6B340")]
    public nint JobItemsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B69280.</summary>
    [FieldOffset(0xC6E0)]
    public ulong Unk_C6E0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC6E8)]
    public ulong Unk_C6E8;

    [FieldOffset(0xC730)]
    [Source("list allocator of the wanted job")]
    public nint WantedItemsAllocator;

    /// <summary>List of the models asked for next, 1C0h bytes each.</summary>
    [FieldOffset(0xC738)]
    [Source("1B6CD70 copies it into the current job and sums the bounds of its items")]
    public nint WantedItemsBegin;

    [FieldOffset(0xC740)]
    [Source("1B6CD70")]
    public nint WantedItemsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B69280.</summary>
    [FieldOffset(0xC750)]
    public ulong Unk_C750;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC758)]
    public ulong Unk_C758;

    /// <summary>Not named yet. Seen: used in addps with GXSR::GXSLODProxyTexProjectionOperator+C780.</summary>
    [FieldOffset(0xC770)]
    public Vector4 Unk_C770;

    /// <summary>Not named yet. Seen: addps GXSR::GXSLODProxyTexProjectionOperator+C770.</summary>
    [FieldOffset(0xC780)]
    public Vector4 Unk_C780;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B692F0.</summary>
    [FieldOffset(0xC7A0)]
    public ulong Unk_C7A0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC7A8)]
    public ulong Unk_C7A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B69280.</summary>
    [FieldOffset(0xC7C0)]
    public ulong Unk_C7C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC7C8)]
    public ulong Unk_C7C8;

    /// <summary>Not named yet. Seen: address passed as r8 to 1B6D970; set to 0; set to 200h.</summary>
    [FieldOffset(0xC810)]
    public ulong Unk_C810;

    /// <summary>Not named yet. Seen: set to 0; set to 0.75f.</summary>
    [FieldOffset(0xC818)]
    public ulong Unk_C818;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xC930)]
    public ulong Unk_C930;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODProxyTexProjectionOperator+C940; set to the result of 1B6FA20; is an index into a table.</summary>
    [FieldOffset(0xC938)]
    public ulong Unk_C938;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add GXSR::GXSLODProxyTexProjectionOperator+C940); passed as rcx to 1B69A50; passed as rdx to 1B69AF0.</summary>
    [FieldOffset(0xC940)]
    public ulong Unk_C940;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0xC958)]
    public nint GXTestVolume;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC968)]
    public ulong Unk_C968;
}
