using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x3A3E818, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSRemoMan Base;

    [FieldOffset(0xA8)]
    [Source("list allocator, constructor 11EEFA0")]
    public nint ActiveRemosAllocator;

    /// <summary>Head of the list of cutscenes that are being played.</summary>
    [FieldOffset(0xB0)]
    [Source("update 11F2E60 takes the first entry as the cutscene that plays")]
    public nint ActiveRemosHead;

    [FieldOffset(0xB8)]
    [Source("list size beside its head")]
    public long ActiveRemoCount;

    [FieldOffset(0xC0)]
    [Source("list allocator, constructor 11EEFA0")]
    public nint RequestedRemosAllocator;

    /// <summary>Head of the list of cutscenes that wait to start.</summary>
    [FieldOffset(0xC8)]
    [Source("11F1340 adds a new CSRemoIns to it when an event asks for a cutscene")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    [FieldOffset(0xD8)]
    [Source("constructor 11EEFA0 makes a CSRemoFactory")]
    public CSRemoFactory* Factory;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 2921E60.</summary>
    [FieldOffset(0xE0)]
    public CSRemoMan_E0* Unk_E0;

    /// <summary>Camera of the current cutscene.</summary>
    [FieldOffset(0xF0)]
    [Source("constructor sets four rows, 11F2E60 copies them from the cutscene")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Field of view of the cutscene camera, in radians.</summary>
    [FieldOffset(0x130)]
    [Source("11F2E60 copies it from the cutscene; starts as 43 degrees in 11F2970")]
    public float CameraFov;

    /// <summary>Near clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x134)]
    [Source("11DD330 passes it to the game camera; starts as 1 in 11F2970")]
    public float CameraNear;

    /// <summary>Far clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x138)]
    [Source("11DCFC0 passes it to the game camera; starts as 500000 in 11F2970")]
    public float CameraFar;

    /// <summary>Not named yet. Seen: returned by 11F0950; asked for through 11F0950 by 11DD3C0.</summary>
    [FieldOffset(0x13C)]
    public float Unk_13C;

    /// <summary>Seconds the cutscene camera takes to blend into the game camera, 0 for no blend.</summary>
    [FieldOffset(0x144)]
    [Source("11EFE20 divides CameraBlendElapsed by it, 11F1A20 waits until the elapsed time reaches it")]
    public float CameraBlendTime;

    /// <summary>Seconds since the blend into the game camera started, which happens after the end of the cutscene.</summary>
    [FieldOffset(0x148)]
    [Source("11F1710 and 11F1A20 add the frame time to it")]
    public float CameraBlendElapsed;

    /// <summary>
    /// Bit 0: IsPlaying. A cutscene is running (11F2E60 (STEP_Update) sets it each frame, 11F2970 (STEP_RegistWait) clears it)<br/>
    /// Bit 1: IsPicturePlaying. The cutscene shows its own picture now; its camera and fades are used and it can be skipped only then (11F2E60 copies it from the cutscene; skip check 11F1610 and the fades need it)<br/>
    /// Bit 8: KeepsCameraForBlend. The camera of a finished cutscene stays in use while it blends into the game camera (11F1710 and 11F1A20 copy it to IsPicturePlaying after the end of the cutscene)<br/>
    /// Bit 12: IsSkipRequested. The current cutscene is to be skipped (11F1610 sets it when the player skips, 11F2E60 then fades out and ends the cutscene)<br/>
    /// Bit 13: IsSkipFading. The screen fades out because the cutscene is skipped (11F2E60 sets it once it has started the fade for a skip)<br/>
    /// </summary>
    [FieldOffset(0x150)]
    public ushort Flags_150;
    public readonly bool IsPlaying => (Flags_150 >> 0 & 1) != 0;
    public readonly bool IsPicturePlaying => (Flags_150 >> 1 & 1) != 0;
    public readonly bool KeepsCameraForBlend => (Flags_150 >> 8 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_150 >> 12 & 1) != 0;
    public readonly bool IsSkipFading => (Flags_150 >> 13 & 1) != 0;

    /// <summary>Debug switch to save the cutscene as single pictures.</summary>
    [FieldOffset(0x178)]
    [Source("11F2E60 saves a picture of every frame to cap_screenshot while it is set")]
    public bool IsCapturing;

    /// <summary>Pictures saved of the current cutscene.</summary>
    [FieldOffset(0x17C)]
    [Source("11F2E60 uses it as the picture number, adds 1 per picture and clears it when no cutscene is captured")]
    public int CapturedFrameCount;

    /// <summary>Folder name for the saved pictures.</summary>
    [FieldOffset(0x180)]
    [Source("11F2E60 makes it from the date and the cutscene's name before the first picture")]
    public DLString CaptureFolder;

    /// <summary>Name of the captured cutscene.</summary>
    [FieldOffset(0x1B0)]
    [Source("11F2E60 puts the cutscene's name there for the file names")]
    public DLString CaptureName;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1E0)]
    [Source("constructor makes a CSRemoPreviewCtrl")]
    public nint PreviewCtrl;
}
