using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameRend::GameRendCameraSet. The camera of the picture and the camera that decides what is in view.</summary>
[GameClass("NS_SPRJ::GameRend::GameRendCameraSet", Vtable = 0x29DF200, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GameRendCameraSet
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Camera the picture is drawn with.</summary>
    [FieldOffset(0x8)]
    [Source("83AC90 makes it; 83A280, text \"m_rendCam\"; 83B150 passes it on as \"RendCam\"")]
    public SprjPersCam* RenderCamera;

    /// <summary>Camera that decides what is in view.</summary>
    [FieldOffset(0x10)]
    [Source("83AC90 makes it; 83A280, text \"m_cullCam\"; 83B010 fills it")]
    public SprjPersCam* CullCamera;
}
