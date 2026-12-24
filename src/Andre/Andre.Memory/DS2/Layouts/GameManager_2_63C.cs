using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>What GameManager points to at 0x63C. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GameManager+63C")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x16AC)]
public unsafe struct GameManager_2_63C
{
    [FieldOffset(0x10)]
    public KatanaDrawScene KatanaDrawScene;

    [FieldOffset(0x13F0)]
    public GXRenderToCubeTexture GXRenderToCubeTexture;

    [FieldOffset(0x1680)]
    public TextureCube TextureCube;

    [FieldOffset(0x1698)]
    public TextureCube TextureCube_1698;
}
