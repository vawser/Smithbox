using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMaker::GXSLODPreviewer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMaker::GXSLODPreviewer", Vtable = 0x3039B40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct GXSLODPreviewer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
