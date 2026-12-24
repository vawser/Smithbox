using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCameraImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCameraImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSCamera
{
    /// <summary>Camera the picture is drawn with.</summary>
    [FieldOffset(0x0)]
    [Source("function 379460 copies the chosen source camera into it each update")]
    public CSPersCam* ResultCamera;

    [FieldOffset(0x8)]
    [Source("function 379460 copies it for the bits 1 and 8 of SourceFlags")]
    public CSPersCam* FirstSource;

    [FieldOffset(0x10)]
    [Source("function 379460 copies it for the bits 2 and 10h of SourceFlags; function 379320 fills it and sets bit 2")]
    public CSPersCam* SecondSource;

    [FieldOffset(0x18)]
    [Source("function 5E32259 copies it for bit 20h of SourceFlags")]
    public CSPersCam* ThirdSource;

    /// <summary>Which source camera drives the picture this frame.</summary>
    [FieldOffset(0x20)]
    [Source("function 379460 tests 20h, 10h, 8, 1 and 2 in that order and clears the low six bits after the update")]
    public int SourceFlags;

    /// <summary>The camera that follows the player.</summary>
    [FieldOffset(0x28)]
    [Source("379030 makes it (1130h bytes, constructor 36C7B0); 3791A0 frees it; the update 379520 updates it")]
    public ChrCam* ChrCam;
}
