using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjCameraImp</summary>
[GameClass("NS_SPRJ::SprjCameraImp", Vtable = 0x2A70D60, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjCamera
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Camera the picture is drawn with.</summary>
    [FieldOffset(0x8)]
    [Source("constructor B22200, checked under the name m_rendCam; B228E0 copies the chosen source camera into it; B22760 hands it out")]
    public SprjPersCam* ResultCamera;

    /// <summary>Camera of normal play.</summary>
    [FieldOffset(0x10)]
    [Source("constructor B22200, checked under the name m_stageCam; B228E0 copies it to ResultCamera for the bits 1 and 8 of SourceFlags")]
    public SprjPersCam* StageCamera;

    /// <summary>Camera of cutscenes.</summary>
    [FieldOffset(0x18)]
    [Source("constructor B22200, checked under the name m_remoCam; B228E0 copies it to ResultCamera for the bits 2 and 10h of SourceFlags")]
    public SprjPersCam* CutsceneCamera;

    /// <summary>Camera moved by hand for tests.</summary>
    [FieldOffset(0x20)]
    [Source("constructor B22200, checked under the name m_debugCam; B228E0 copies it to ResultCamera for the bits 4 and 20h of SourceFlags")]
    public SprjPersCam* DebugCamera;

    /// <summary>Which camera drives the picture this frame, the first that is set in this order: 20h debug, 10h cutscene, 8 or 1 stage, 2 cutscene, 4 debug.</summary>
    [FieldOffset(0x28)]
    [Source("B228E0 picks the source camera that is copied to ResultCamera by it and clears the low six bits after each update")]
    public int SourceFlags;
}
