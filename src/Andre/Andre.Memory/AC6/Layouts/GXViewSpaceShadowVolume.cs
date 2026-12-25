using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXViewSpaceShadowVolume</summary>
[GameClass("GXSR::GXViewSpaceShadowVolume", Vtable = 0x3F97DB8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXViewSpaceShadowVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 258E6A0 stores its argument; 258E9F0 makes the texture with it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 26772A0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Cells of the volume across the picture.</summary>
    [FieldOffset(0x18)]
    [Source("inferred: constructor 258E6A0 sets it to 128, followed by 64 and 64; no function that reads it was found")]
    public uint Width;

    /// <summary>Cells of the volume down the picture.</summary>
    [FieldOffset(0x1C)]
    [Source("inferred: constructor 258E6A0 sets it to 64; no function that reads it was found")]
    public uint Height;

    /// <summary>Cells of the volume away from the camera.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: constructor 258E6A0 sets it to 64; no function that reads it was found")]
    public uint Depth;

    [FieldOffset(0x24)]
    [Source("function 258E9F0 sets it after it made the texture, 258E940 clears it when that is released")]
    public bool IsCreated;

    /// <summary>How much light reaches each cell.</summary>
    [FieldOffset(0x28)]
    [Source("function 258E9F0 makes it as a 3D texture and gives it to the object that fills the volume")]
    public GXTexture3D* ShadowTexture;
}
