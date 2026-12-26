using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODProxyTexProjectionOperator. Meant to draw a simple stand-in model into textures. This game makes it but never runs it.</summary>
[GameClass("GXSR::GXSLODProxyTexProjectionOperator", Vtable = 0x32663D8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GXSLODProxyTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>vtable of an embedded GXSR::GXSLODItem, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint GXSLODItem;

    /// <summary>Draws a model into the textures.</summary>
    [FieldOffset(0x78)]
    [Source("2EB3B0 stores the maker's ItemProjector there")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>Not named yet. Seen: passed as rcx to 123500; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}
