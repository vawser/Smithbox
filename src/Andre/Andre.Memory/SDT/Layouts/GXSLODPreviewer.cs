using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODDataMaker::GXSLODPreviewer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMaker::GXSLODPreviewer", Vtable = 0x325AC18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct GXSLODPreviewer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;
}
