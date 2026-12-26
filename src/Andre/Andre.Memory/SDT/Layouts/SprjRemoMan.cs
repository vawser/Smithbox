using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("NS_SPRJ::SprjRemoMan", Vtable = 0x2B3F9A8, Size = 0x1D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct SprjRemoMan
{
    [FieldOffset(0x0)]
    public SprjStepLocal_SprjRemoMan Base;

    [FieldOffset(0xA8)]
    [Source("list allocator, constructor EC5670")]
    public nint ActiveRemosAllocator;

    /// <summary>Head of the list of cutscenes that are being played.</summary>
    [FieldOffset(0xB0)]
    [Source("EC8570 takes the first entry as the cutscene that plays")]
    public nint ActiveRemosHead;

    [FieldOffset(0xB8)]
    [Source("list size beside its head")]
    public long ActiveRemoCount;

    [FieldOffset(0xC0)]
    [Source("list allocator, constructor EC5670")]
    public nint RequestedRemosAllocator;

    /// <summary>Head of the list of cutscenes that wait to start.</summary>
    [FieldOffset(0xC8)]
    [Source("EC7360 adds a new cutscene to it when an event asks for one")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    [FieldOffset(0xD8)]
    [Source("constructor EC5670 makes it")]
    public SprjRemoFactory* Factory;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of NS_SPRJ::SprjRemoMan+E0.</summary>
    [FieldOffset(0xE0)]
    public SprjRemoMan_E0* Unk_E0;

    /// <summary>Camera of the current cutscene.</summary>
    [FieldOffset(0xF0)]
    [Source("EC8570 copies it from the cutscene, ED1890 hands it to the game camera A76CC0")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Vertical field of view of the cutscene camera in radians.</summary>
    [FieldOffset(0x130)]
    [Source("EC8570 copies it from the cutscene (EC3610), ED1840 hands it to the game camera (A76CC0); starts at 43 degrees")]
    public float CameraFov;

    /// <summary>Focus distance of the cutscene camera in metres, for the depth of field. Counts only with HasFocusDistance.</summary>
    [FieldOffset(0x134)]
    [Source("EC8570 copies it from the cutscene (EC36E0), ED1910 hands it to GameRend (A76CC0), 83B150 uses it in place of the value with the debug text フォーカス距離(m)")]
    public float CameraFocusDistance;

    /// <summary>Seconds the cutscene camera takes to blend into the game camera, 0 for no blend.</summary>
    [FieldOffset(0x138)]
    [Source("EC65D0 divides CameraBlendElapsed by it, A76CC0 hands the result to GameRend as the blend rate; EC7A20 (STEP_EpilogWait) waits until it is over")]
    public float CameraBlendTime;

    /// <summary>Seconds since the blend into the game camera started, which happens after the end of the cutscene.</summary>
    [FieldOffset(0x13C)]
    [Source("EC7A20 (STEP_EpilogWait) counts it up, EC8570 clears it")]
    public float CameraBlendElapsed;

    /// <summary>ID of the cutscene that played last, -1 for none.</summary>
    [FieldOffset(0x140)]
    [Source("EC7730 (STEP_Epilog) stores the ID of the cutscene that ended (EC37A0)")]
    public int LastCutsceneId;

    /// <summary>
    /// Bit 0: IsPlaying. A cutscene is running (EC8570 (STEP_Update) sets it each frame, EC82A0 (STEP_RegistWait) clears it; ED1A70 returns it to the map step)<br/>
    /// Bit 1: IsPicturePlaying. The cutscene shows its own picture now; its camera is used only then (EC8570 copies it from the cutscene (EC32E0); the camera getters need it (EC6920))<br/>
    /// Bit 2: AllowsOcclusionTest. Things hidden behind others may be left out of the picture (EC8570 copies it from the cutscene (EC3BF0), ED19B0 hands it to StageRend.IsOcclusionTestAllowed (A76CC0))<br/>
    /// Bit 5: HasFocusDistance. The cutscene sets the focus distance of the camera (EC8570 copies it from the cutscene (EC3CB0), 83B150 uses CameraFocusDistance only with it (A76CC0))<br/>
    /// Bit 6: KeepsWorldRunning. The game world goes on during the cutscene (EC8570 copies it from the cutscene (EC3DA0); A6D490 stops the update of the game world while a cutscene without it runs (ED1A80))<br/>
    /// Bit 8: PlaysInGameScene. The cutscene plays inside the running game: the game's characters, effects and sounds stay, and the camera can blend into the game camera at the end. Without it they are left out, and the screen is black before and after the cutscene (EC8570 copies it from the cutscene (EC3C60); ED1A90 hands it to GameRend.DrawsCharacters (A76CC0); without it A6D490 hides groups of effects and EC8570 pauses the sounds; EC8570 and EC7A20 keep the camera of a finished cutscene only with it)<br/>
    /// Bit 9: IsSkipRequested. The current cutscene is to be skipped (EC7600 sets it when the player skips outside of a session; EC9010 for a skip in a session, also one of another player)<br/>
    /// </summary>
    [FieldOffset(0x144)]
    public ushort Flags_144;
    public readonly bool IsPlaying => (Flags_144 >> 0 & 1) != 0;
    public readonly bool IsPicturePlaying => (Flags_144 >> 1 & 1) != 0;
    public readonly bool AllowsOcclusionTest => (Flags_144 >> 2 & 1) != 0;
    public readonly bool HasFocusDistance => (Flags_144 >> 5 & 1) != 0;
    public readonly bool KeepsWorldRunning => (Flags_144 >> 6 & 1) != 0;
    public readonly bool PlaysInGameScene => (Flags_144 >> 8 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_144 >> 9 & 1) != 0;

    /// <summary>Light and fog settings of the cutscene.</summary>
    [FieldOffset(0x148)]
    [Source("EC8570 copies it from the cutscene (EC37B0), ED1970 hands it to StageRend.SceneDrawParamOverride2 (A76CC0)")]
    public nint SceneDrawParam;

    /// <summary>Debug switch to save the cutscene as single pictures.</summary>
    [FieldOffset(0x150)]
    [Source("EC72C0; debug menu ED21C0 text SerialCapture; EC8570 saves a picture of every frame while it is set")]
    public bool IsCapturing;

    /// <summary>Pictures saved of the current cutscene.</summary>
    [FieldOffset(0x154)]
    [Source("EC8570 uses it as the picture number and adds 1 per picture")]
    public int CapturedFrameCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>The music before the cutscene is paused.</summary>
    [FieldOffset(0x1B8)]
    [Source("EC7360 copies doPausePrevCutsceneBgm of CutsceneParam")]
    public bool PausesPreviousBgm;

    /// <summary>Seconds the music takes to fade in.</summary>
    [FieldOffset(0x1BC)]
    [Source("EC7360 copies bgmFadeinTime of CutsceneParam")]
    public float BgmFadeInTime;

    /// <summary>Points to a NS_SPRJ::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor EC5670 makes it")]
    public nint PreviewCtrl;
}
