using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODDataMaker::GXSLODPreviewer</summary>
[GameClass("GXSR::GXSLODDataMaker::GXSLODPreviewer", Vtable = 0x325AC18, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct GXSLODPreviewer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    [Source("2EEC80 makes PreviewTexture with it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXSLODBillboardResourceMetaDataBase GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0xD0)]
    [Source("2EEC80 makes it with the size and formats of the second texture layout and copies the model's billboard into it")]
    public GXSLODBillboardTexture* PreviewTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EEA70.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;
}
