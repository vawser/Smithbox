using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>What GameManager points to at 0x1130. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GameManager+1130")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2150)]
public unsafe struct GameManager_2_1130
{
    [FieldOffset(0x10)]
    public KatanaDrawScene KatanaDrawScene;

    [FieldOffset(0x1CD0)]
    public GXRenderToCubeTexture GXRenderToCubeTexture;

    [FieldOffset(0x2110)]
    public TextureCube TextureCube;

    [FieldOffset(0x2138)]
    public TextureCube TextureCube_2138;
}
