using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMaker::GXSLODPreviewer</summary>
[GameClass("GXSR::GXSLODDataMaker::GXSLODPreviewer", Vtable = 0x3039B40, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct GXSLODPreviewer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    [Source("1B5BA70 makes PreviewTexture with it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXSLODBillboardResourceMetaDataBase GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0x130)]
    [Source("1B5BA70 makes it with the size and formats of the second texture layout and copies the model's billboard into it")]
    public GXSLODBillboardTexture* PreviewTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B59BC0.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
