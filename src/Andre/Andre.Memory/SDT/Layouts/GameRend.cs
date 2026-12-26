using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameRend. Decides which camera the picture is drawn with: the game's, the cutscene's or a debug camera.</summary>
[GameClass("NS_SPRJ::GameRend", Vtable = 0x29DF210, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GameRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("83AC90 makes its two cameras; 83ABA0 releases them")]
    public GameRendCameraSet CameraSet;

    /// <summary>Debug: the game's own camera, kept to draw its field of view. The CullCamera is the same only with UsesCullCamera.</summary>
    [FieldOffset(0x28)]
    [Source("839CC0, text \"m_cullCamForDbg\"; 83B010 always copies the game's own camera to it, 83B150 the CullCamera during a cutscene; 83B150 draws its field of view with ShowCullCamera")]
    public SprjPersCam* DebugCullCamera;

    /// <summary>The cutscene's camera is used in this frame.</summary>
    [FieldOffset(0x50)]
    [Source("83AFA0 sets it when a cutscene hands over its camera (A76CC0); 83B150 clears it every frame")]
    public bool UsesCutsceneCamera;

    /// <summary>Characters are drawn in this frame. A cutscene can turn it off.</summary>
    [FieldOffset(0x51)]
    [Source("A76CC0 takes it from the cutscene (ED1A90); 83B150 passes it to 83C130, which leaves out the group \"Chr\" of the debug menu 83A5C0 without it; set back to 1 every frame")]
    public bool DrawsCharacters;

    /// <summary>Vertical field of view of the cutscene camera in radians.</summary>
    [FieldOffset(0x54)]
    [Source("83AFA0 stores the cutscene's angle; 83B150 blends it with the angle of the render camera; starts at 43 degrees")]
    public float CutsceneFieldOfView;

    /// <summary>How far the picture has moved from the cutscene camera to the game camera: 0 is the cutscene camera, 1 the game camera.</summary>
    [FieldOffset(0x58)]
    [Source("83AFA0 stores it (ED1820); 83B150 moves from the cutscene camera to the game camera by it")]
    public float CutsceneBlendRate;

    /// <summary>Place and direction of the cutscene camera in the world.</summary>
    [FieldOffset(0x60)]
    [Source("83AFA0 stores the cutscene's matrix; 83B150 blends it with the render camera")]
    public Matrix4x4 CutsceneCameraMatrix;

    /// <summary>Debug: keep the depth of field while the free camera is used.</summary>
    [FieldOffset(0xC0)]
    [Source("debug menu 83A5C0, group \"DOF\", \"デバッグカメラ時も有効\"; without it 83B150 resets the lens simulation (107B230) every frame while the free camera is on")]
    public bool DofWithDebugCamera;

    /// <summary>Lets the game set the focus distance of the depth of field.</summary>
    [FieldOffset(0xC1)]
    [Source("debug menu 83A5C0, group \"DOF\", \"タイトル側からのパラメータ設定\"; 83B150 sets no focus distance without it; starts at 1")]
    public bool SetsFocusDistance;

    /// <summary>Outside of cutscenes, leave the focus to the renderer and ignore FocusDistance. The game writes it every frame.</summary>
    [FieldOffset(0xC2)]
    [Source("debug menu 83A5C0, group \"DOF\", \"オートフォーカス\"; 83B150 does not use FocusDistance with it; starts at 1; 734640 sets it each frame, to 0 only when the game camera gives a focus distance")]
    public bool IsAutoFocus;

    /// <summary>Focus distance outside of cutscenes, in metres. Used only without IsAutoFocus.</summary>
    [FieldOffset(0xC4)]
    [Source("debug menu 83A5C0, \"フォーカス距離(m)\"; 83AF70 stores a distance less FocusDistanceOffset, at least 0; 83B150 hands it to the renderer (142A60)")]
    public float FocusDistance;

    /// <summary>Metres by which the focus is moved closer to the camera.</summary>
    [FieldOffset(0xC8)]
    [Source("debug menu 83A5C0, \"フォーカス距離オフセット(m)\"; 83AF70 takes it off the distance; starts at 0.25")]
    public float FocusDistanceOffset;

    /// <summary>The cutscene sets the focus distance.</summary>
    [FieldOffset(0xCC)]
    [Source("A76CC0 takes it from the cutscene (ED19C0); 83B150 uses CutsceneFocusDistance only with it")]
    public bool HasCutsceneFocusDistance;

    /// <summary>Focus distance during a cutscene, in metres.</summary>
    [FieldOffset(0xD0)]
    [Source("A76CC0 takes it from the cutscene (ED1910); 83B150 hands it to the renderer (142A60) in place of FocusDistance")]
    public float CutsceneFocusDistance;

    /// <summary>Decide what is in view with the game's own camera instead of the camera of the picture. Only the debug menu turns it on.</summary>
    [FieldOffset(0xDE)]
    [Source("debug menu 83A5C0, \"UseCullCam\"; 83B010 copies the game's own camera to the cull camera with it, the camera of the picture without it; starts at 0")]
    public bool UsesCullCamera;

    /// <summary>Debug: show the field of view of DebugCullCamera; 0 is off, 1 draws the outline, 2 fills it too.</summary>
    [FieldOffset(0xDF)]
    [Source("debug menu 83A5C0, \"DispCullCamFrustum\", 0 to 2; 83B150 draws the outline of DebugCullCamera's field of view with it, and filled as well for 2")]
    public byte ShowCullCamera;

    /// <summary>Debug: mode of the free camera; 0 is off, 1 and 2 let it be moved, 3 keeps it where it is.</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu 83A5C0, \"フリーカメラモード\"; 83BDA0 steps it through 0 to 3 and moves the free camera in 1 and 2; 83B150 draws with the free camera when it is not 0")]
    public int DebugCameraMode;

    /// <summary>Debug: camera that can be flown around.</summary>
    [FieldOffset(0xE8)]
    [Source("839CC0, text \"m_dbgFreeCamera\"; 83B150 copies it to the render camera")]
    public SprjDebugCam* DebugFreeCamera;

    /// <summary>Debug: moves the free camera with the mouse.</summary>
    [FieldOffset(0xF0)]
    [Source("839CC0, text \"m_dbgMouseCamera\"; 83BDA0 moves the free camera with it")]
    public nint DebugMouseCamera;

    /// <summary>Field of view the free camera starts with, in degrees.</summary>
    [FieldOffset(0xF8)]
    [Source("839CC0 turns the angle of the free camera into degrees; 83C3C0 gives it to the debug menu as the default value")]
    public float DebugCameraDefaultFov;

    /// <summary>The camera may shake. The rumble of the controller is not affected.</summary>
    [FieldOffset(0xFC)]
    [Source("debug menu 83A5C0, \"カメラ振動が有効か\"; 83B150 adds the shake to the render camera and to the cull camera only with it; starts at 1")]
    public bool IsCameraShakeEnabled;
}
