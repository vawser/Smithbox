using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODDataMaker::GXSLODPreviewer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMaker::GXSLODPreviewer")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXSLODPreviewer
{
    [FieldOffset(0x18)]
    [Source("22F6140 makes PreviewTexture with it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXSLODBillboardResourceMetaDataBase GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0x150)]
    [Source("22F6140 makes it with the size and formats of the second texture layout and copies the model's billboard into it")]
    public GXSLODBillboardTexture* PreviewTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 22F2D70.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;
}
