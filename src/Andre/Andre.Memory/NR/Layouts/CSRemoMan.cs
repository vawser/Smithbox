using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2C809D0, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSRemoMan Base;

    [FieldOffset(0xA8)]
    [Source("list allocator, constructor BD3450")]
    public nint ActiveRemosAllocator;

    /// <summary>Head of the list of cutscenes that are being played.</summary>
    [FieldOffset(0xB0)]
    [Source("update takes the first entry as the cutscene that plays")]
    public nint ActiveRemosHead;

    [FieldOffset(0xB8)]
    [Source("list size beside its head")]
    public long ActiveRemoCount;

    [FieldOffset(0xC0)]
    [Source("list allocator, constructor BD3450")]
    public nint RequestedRemosAllocator;

    /// <summary>Head of the list of cutscenes that wait to start.</summary>
    [FieldOffset(0xC8)]
    [Source("same use as in ER, function BD3450")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rdx to 27FE370.</summary>
    [FieldOffset(0xD8)]
    public CSRemoMan_D8* Unk_D8;

    [FieldOffset(0xE0)]
    public CSRemoFactory* RemoFactory;

    [FieldOffset(0xE8)]
    public CSSyncTimingSendReceiver* SyncTimingSendReceiver;

    [FieldOffset(0xF0)]
    [Source("vector allocator, constructor BD3450")]
    public nint ReleasedRemosAllocator;

    /// <summary>Cutscenes that another player let go on, entries of 8 bytes: int ID and float seconds left.</summary>
    [FieldOffset(0xF8)]
    [Source("BD77D0 adds the cutscene ID that session message 66 brings with 10 seconds of time, and lets the current cutscene go on through BD1440 when its ID is here")]
    public nint ReleasedRemosBegin;

    [FieldOffset(0x100)]
    [Source("BD77D0 raises it for each new entry")]
    public nint ReleasedRemosEnd;

    [FieldOffset(0x108)]
    [Source("BD3280 makes the array larger when ReleasedRemosEnd reaches it")]
    public nint ReleasedRemosCapacityEnd;

    /// <summary>The current cutscene has a camera of its own.</summary>
    [FieldOffset(0x110)]
    [Source("BC7860 only hands CameraMatrix to the camera when BD5360 returns it")]
    public bool HasCameraMatrix;

    /// <summary>Camera of the current cutscene.</summary>
    [FieldOffset(0x120)]
    [Source("BC7860 gives it to C3CFD0 through BD4B60")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Field of view of the cutscene camera, in radians.</summary>
    [FieldOffset(0x160)]
    [Source("BC77D0 gives it to C3CFD0 in place of the field of view at camera +50; starts as 43 degrees")]
    public float CameraFov;

    /// <summary>Near clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x164)]
    [Source("BC7D80 gives it to C3CFD0 in place of the near distance at camera +58")]
    public float CameraNear;

    /// <summary>Far clip distance of the cutscene camera, in metres.</summary>
    [FieldOffset(0x168)]
    [Source("BC7740 gives it to C3CFD0 in place of the far distance at camera +5C; starts as 10000")]
    public float CameraFar;

    /// <summary>Not named yet. Seen: returned by BD4C50; asked for through BD4C50 by BC7E10.</summary>
    [FieldOffset(0x16C)]
    public float Unk_16C;

    /// <summary>How far the cutscene camera has blended into the game camera, from 0 to 1.</summary>
    [FieldOffset(0x170)]
    [Source("BD4530 limits it to 0 to 1; BC7740, BC77D0 and BC7D80 take that share of the game camera and the rest of the cutscene's")]
    public float CameraBlendRate;

    /// <summary>
    /// Bit 1: IsPicturePlaying. The cutscene shows its own picture now; its camera and fades are used and it can be skipped only then (BD48D0 returns it to the camera getters BC7740, BC77D0, BC7D80 and BC7E10, which else keep the game camera; the skip checks need it too)<br/>
    /// Bit 9: IsSkipRequested. The current cutscene is to be skipped (BD5710 sets it when the player skips, the update sets it when another player did)<br/>
    /// </summary>
    [FieldOffset(0x178)]
    public ushort Flags_178;
    public readonly bool IsPicturePlaying => (Flags_178 >> 1 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_178 >> 9 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to AC9A06.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to AC9A06.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor makes a CSRemoPreviewCtrl")]
    public nint PreviewCtrl;
}
