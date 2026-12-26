using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::StageRend points to at 0x28. It has no vtable, so the game doesn't tell its name. Two cameras that a scene is drawn with.</summary>
[GameClass("NS_SPRJ::StageRend+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct GXSgCamera
{
    /// <summary>Camera of the frame.</summary>
    [FieldOffset(0x0)]
    [Source("1079790 constructs it with 18B590; 1F9D10 copies the camera of the frame into it")]
    public GXCamera Camera;

    /// <summary>A second copy of the camera, which a debug switch can hold still.</summary>
    [FieldOffset(0x90)]
    [Source("1079790 constructs it with 18B590; 1F9D10 copies the camera of the frame into it too, unless a debug flag is set")]
    public GXCamera SecondCamera;
}
