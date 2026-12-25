using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCameraImp</summary>
[GameClass("CS::CSCameraImp", Vtable = 0x2A2D000, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSCamera
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Camera the picture is drawn with.</summary>
    [FieldOffset(0x8)]
    [Source("the chosen source camera is copied into it each update")]
    public CSPersCam* ResultCamera;

    [FieldOffset(0x10)]
    [Source("copied to ResultCamera for the bits 1 and 8 of SourceFlags")]
    public CSPersCam* FirstSource;

    [FieldOffset(0x18)]
    [Source("copied to ResultCamera for the bits 2 and 10h of SourceFlags")]
    public CSPersCam* SecondSource;

    [FieldOffset(0x20)]
    [Source("copied to ResultCamera for the bits 4 and 20h of SourceFlags")]
    public CSPersCam* ThirdSource;

    /// <summary>Which camera drives the picture this frame, highest bit first: 20h the third, 10h the second, 8 or 1 the first, 2 the second, 4 the third.</summary>
    [FieldOffset(0x28)]
    [Source("picks which of the three source cameras is copied to the result, low six bits cleared after each update")]
    public int SourceFlags;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
