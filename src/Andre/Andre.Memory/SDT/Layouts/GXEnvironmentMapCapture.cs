using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12598. It has no vtable, so the game doesn't tell its name. Draws the scene into the six faces of a cube map, one face at a time. A debug tool; it only exists when the renderer is started with it.</summary>
[GameClass("GXSR::GXRenderingSystem+12598")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11338)]
public unsafe struct GXEnvironmentMapCapture
{
    /// <summary>Scene context the faces are drawn with.</summary>
    [FieldOffset(0x0)]
    [Source("the constructor 158F00 calls the constructor of GXSceneContext (13CB60) on it; 2D97C0 sets it up as a square of the capture resolution")]
    public GXSceneContext FaceContext;

    /// <summary>Cube map the faces are drawn into.</summary>
    [FieldOffset(0x112E0)]
    [Source("2D97C0 makes it with the capture resolution; the editor 2DA080 shows it as \"Generated Cubemap\"; 2D8E60 draws into it")]
    public GXTextureCube* CapturedCube;

    /// <summary>Asks for the faces to be drawn. Nothing in this game sets it.</summary>
    [FieldOffset(0x112E8)]
    [Source("2D8D30 draws no face when this and IsCaptureEnabled are both 0; starts at 0 in 158F00")]
    public int CaptureRequested;

    /// <summary>Always 0 in this game.</summary>
    [FieldOffset(0x112EC)]
    [Source("2D8D30 stops drawing at 2; CsEnvMapCaptureIns waits until it is 0 (15F760); only 158F00 writes it")]
    public int CaptureState;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x112F0)]
    public ulong Unk_112F0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x112F8)]
    public ulong Unk_112F8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x11310)]
    public ulong Unk_11310;

    [FieldOffset(0x11320)]
    [Source("2DA080; label \"Enable Capture\"; 2D8D30 draws faces while it is set")]
    public bool IsCaptureEnabled;

    [FieldOffset(0x11321)]
    [Source("2DA080; label \"Disable MainSceneRender\"; 2D8B80 leaves out the normal picture when this and IsCaptureEnabled are set")]
    public bool SkipsMainScene;

    /// <summary>File dialog for saving the cube map.</summary>
    [FieldOffset(0x11328)]
    [Source("2DA080 makes it for the default name export_envmap.dds; 2D9F20 asks it for the path and saves CapturedCube there")]
    public nint SaveDialog;

    [FieldOffset(0x11330)]
    [Source("2DA080; label \"Enable EnveMap Reflection\"; 15F780 sets it")]
    public bool EnvironmentReflectionEnabled;

    [FieldOffset(0x11331)]
    [Source("2DA080; label \"Enable Sky Simulation\"; 15F7C0 sets it; 2D9920 then sets the context up with the sky simulation")]
    public bool SkySimulationEnabled;

    /// <summary>Face being drawn.</summary>
    [FieldOffset(0x11334)]
    [Source("2D8D30 stores the face, 0 to 5; 2D5F80 turns the camera to it")]
    public int FaceIndex;
}
