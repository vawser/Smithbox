using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXBS::GXToneMapFilter points to at 0x30. It has no vtable, so the game doesn't tell its name. Draws dirt spots on the lens, lit by a blurred copy of the bloom.</summary>
[GameClass("GXBS::GXToneMapFilter+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXLensDirtFilter
{
    /// <summary>Not named yet. Seen: passed as rcx to 28EEC10; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Buffer with the vertices of the spots.</summary>
    [FieldOffset(0x8)]
    [Source("2585D50 creates it; 2585FF0 writes 40h bytes per spot into it and draws them")]
    public nint ParticleBuffer;

    [FieldOffset(0x10)]
    [Source("2585D50 creates it; 2585FF0 binds it as 16 bit index buffer")]
    public nint IndexBuffer;

    [FieldOffset(0x18)]
    [Source("2585D50 stores the setup, 2585FF0 corrects the shape of the spots with it")]
    public int Width;

    [FieldOffset(0x1C)]
    [Source("see Width; 2585FF0 divides it by Width")]
    public int Height;

    [FieldOffset(0x20)]
    [Source("2585FF0 doubles Width when it is set")]
    public bool IsHalfWidth;

    [FieldOffset(0x28)]
    [Source("last word of the setup of 2585D50; 2585FF0 binds it for the draw")]
    public nint BlendState;

    [FieldOffset(0x30)]
    [Source("2585D50 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x38)]
    [Source("2585D50 makes it with 10h bytes; 2585FF0 fills it with LensDirtLuminance and the size of the spots")]
    public nint ConstantBuffer;

    [FieldOffset(0x48)]
    [Source("2585D50 loads \"LensDirt_ParticleVS\"")]
    public nint VertexShader;

    [FieldOffset(0x50)]
    [Source("2585D50 loads \"LensDirt_DrawDirtPS\"")]
    public nint PixelShader;
}
