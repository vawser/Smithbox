using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSColorChecker. Shows a colour chart in the world, for development</summary>
[GameClass("NS_SPRJ::CSColorChecker", Vtable = 0x2B683F8, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSColorChecker
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSColorChecker Base;

    /// <summary>Not named yet. Seen: set to the result of F188E0; passed as rcx to F18920; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0xA8)]
    public nint Unk_A8;

    /// <summary>The loaded file of the chart; null for none</summary>
    [FieldOffset(0xB0)]
    [Source("FB65C0 releases it through the file manager and clears it")]
    public nint FileCap;

    /// <summary>Allocator of the memory at ModelsBegin</summary>
    [FieldOffset(0xB8)]
    [Source("FB65C0 frees each and lets the list go in the last step")]
    public nint ModelsAllocator;

    /// <summary>The objects of the chart, 8 bytes each</summary>
    [FieldOffset(0xC0)]
    [Source("FB65C0 frees each and lets the list go in the last step")]
    public nint ModelsBegin;

    /// <summary>End of the used entries at ModelsBegin</summary>
    [FieldOffset(0xC8)]
    [Source("FB65C0 frees each and lets the list go in the last step")]
    public nint ModelsEnd;

    /// <summary>End of the memory at ModelsBegin</summary>
    [FieldOffset(0xD0)]
    [Source("FB65C0 frees each and lets the list go in the last step")]
    public nint ModelsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as rcx to FB6EE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Position and axes of the camera, to place the chart by</summary>
    [FieldOffset(0xE0)]
    [Source("107B640 copies SprjCam.WorldMatrix here every time the camera is set")]
    public Matrix4x4 CameraMatrix;
}
