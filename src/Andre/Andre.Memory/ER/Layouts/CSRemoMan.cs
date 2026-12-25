using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2B57FC8, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSRemoMan Base;

    [FieldOffset(0xA8)]
    [Source("list allocator, constructor AA9C00")]
    public nint ActiveRemosAllocator;

    /// <summary>Head of the list of cutscenes that are being played.</summary>
    [FieldOffset(0xB0)]
    [Source("update takes the first entry as the cutscene that plays")]
    public nint ActiveRemosHead;

    [FieldOffset(0xB8)]
    [Source("list size beside its head")]
    public long ActiveRemoCount;

    [FieldOffset(0xC0)]
    [Source("list allocator, constructor AA9C00")]
    public nint RequestedRemosAllocator;

    /// <summary>Head of the list of cutscenes that wait to start.</summary>
    [FieldOffset(0xC8)]
    [Source("AABAB0 adds a new CSRemoIns to it when an event asks for a cutscene")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    [FieldOffset(0xD8)]
    [Source("constructor makes a CSRemoFactory")]
    public CSRemoFactory* Factory;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to E1D770.</summary>
    [FieldOffset(0xE0)]
    public CSRemoMan_E0* Unk_E0;

    /// <summary>The current cutscene has a camera of its own.</summary>
    [FieldOffset(0xE8)]
    [Source("A9E2B0 reads it through AABA30 before it hands CameraMatrix to the game camera; AAD0B0 copies it from the cutscene")]
    public bool HasCameraMatrix;

    /// <summary>Camera of the current cutscene.</summary>
    [FieldOffset(0xF0)]
    [Source("AAD0B0 copies it from the cutscene (AA7970), A9E2B0 hands it to the game camera B03F60")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Field of view of the cutscene camera, in radians.</summary>
    [FieldOffset(0x130)]
    [Source("AAD0B0 copies it from the cutscene, A9E260 gives it to B03F60 in place of the field of view at camera +50; starts as 43 degrees")]
    public float CameraFov;

    /// <summary>Near clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x134)]
    [Source("AAD0B0 copies it from the cutscene, A9E330 gives it to B03F60 in place of the near distance at camera +58")]
    public float CameraNear;

    /// <summary>Far clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x138)]
    [Source("AAD0B0 copies it from the cutscene, A9E1D0 gives it to B03F60 in place of the far distance; starts as 10000")]
    public float CameraFar;

    /// <summary>Not named yet. Seen: returned by AAB490; asked for through AAB490 by A9E3C0.</summary>
    [FieldOffset(0x13C)]
    public float Unk_13C;

    /// <summary>Seconds the cutscene camera takes to blend into the game camera, 0 for no blend.</summary>
    [FieldOffset(0x140)]
    [Source("AAAD30 divides CameraBlendElapsed by it, A9E330 mixes cutscene and game camera with the result")]
    public float CameraBlendTime;

    /// <summary>Seconds since the blend into the game camera started, which happens after the end of the cutscene.</summary>
    [FieldOffset(0x144)]
    [Source("AAD0B0 sets it to 0 while the cutscene plays, AAC220 adds the frame time after its end, AAAD30 divides it by CameraBlendTime")]
    public float CameraBlendElapsed;

    /// <summary>ID of the cutscene whose end is being handled, -1 for none.</summary>
    [FieldOffset(0x148)]
    [Source("inferred: AAC220, the step after the end of a cutscene, compares it with cutscene IDs, AADDA0 falls back on it; -1 in the constructor, the place that writes it wasn't found")]
    public int EpilogRemoId;

    /// <summary>
    /// Bit 0: IsPlaying. A cutscene is running (AAD0B0 (STEP_Update) sets it each frame, AACDC0 (STEP_RegistWait) clears it; A9E480 tells MoveMapStep)<br/>
    /// Bit 1: IsPicturePlaying. The cutscene shows its own picture now; its camera and fades are used and it can be skipped only then (AAD0B0 copies it from the cutscene, where AA88F0 sets it each frame while the sequencer has a current cut; the camera getters, the fades and the skip checks need it)<br/>
    /// Bit 8: KeepsCameraForBlend. The camera of a finished cutscene stays in use while it blends into the game camera (AAC220 copies it to HasCameraMatrix and IsPicturePlaying after the end of the cutscene; the cutscene's data decides it)<br/>
    /// Bit 9: IsSkipRequested. The current cutscene is to be skipped (AABC90 sets it when the player skips, the update sets it when another player did)<br/>
    /// </summary>
    [FieldOffset(0x14C)]
    public ushort Flags_14C;
    public readonly bool IsPlaying => (Flags_14C >> 0 & 1) != 0;
    public readonly bool IsPicturePlaying => (Flags_14C >> 1 & 1) != 0;
    public readonly bool KeepsCameraForBlend => (Flags_14C >> 8 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_14C >> 9 & 1) != 0;

    /// <summary>Debug switch to save the cutscene as single pictures.</summary>
    [FieldOffset(0x158)]
    [Source("AAD0B0 asks for a fixed frame step while it is set and saves a screenshot of every frame to cap_screenshot")]
    public bool IsCapturing;

    /// <summary>Pictures saved of the current cutscene.</summary>
    [FieldOffset(0x15C)]
    [Source("AAD0B0 uses it as the picture number, adds 1 per picture and clears it when no cutscene is captured")]
    public int CapturedFrameCount;

    /// <summary>Folder name for the saved pictures.</summary>
    [FieldOffset(0x160)]
    [Source("AAD0B0 makes it from the text win64_gr_ and date and time when a capture starts")]
    public DLString CaptureFolder;

    /// <summary>Name of the captured cutscene.</summary>
    [FieldOffset(0x190)]
    [Source("AAD0B0 sets it from the cutscene's ID when a capture starts and puts it into each file name")]
    public DLString CaptureName;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor makes a CSRemoPreviewCtrl")]
    public nint PreviewCtrl;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to E1D770; passed as rcx to CA4590.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; passed as rcx to CA4330; passed as rcx to AAA470.</summary>
    [FieldOffset(0x1D8)]
    public CSRemoMan_1D8* Unk_1D8;
}
