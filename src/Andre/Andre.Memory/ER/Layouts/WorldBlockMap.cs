using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockMap. The map pieces of one map block</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2A947C0, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The block's entry in the loaded map information.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument, map ID and params are taken from it")]
    public nint BlockInfo;

    /// <summary>Map ID of the block, one byte per part (m60_42_36_00 = 0x3C2A2400).</summary>
    [FieldOffset(0x18)]
    [Source("built from the block's area, block, region and index")]
    public int MapId;

    /// <summary>The block's map pieces have been created.</summary>
    [FieldOffset(0x1C)]
    [Source("update does nothing while it is 0, unload clears it")]
    public bool HasMapPieces;

    /// <summary>All map pieces wanted now are loaded.</summary>
    [FieldOffset(0x1D)]
    [Source("update sets it when no piece is loading and all wanted ones are finished")]
    public bool IsReady;

    /// <summary>The block has been ready for more than two frames.</summary>
    [FieldOffset(0x1E)]
    [Source("update sets it once IsReady held for more than 2 frames")]
    public bool IsReadyForFrames;

    /// <summary>Map pieces appear at once, without a fade.</summary>
    [FieldOffset(0x1F)]
    [Source("update skips the fade code when it is set")]
    public bool DisablesFade;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x22)]
    public byte Unk_22;

    /// <summary>The block is registered with the environment map manager.</summary>
    [FieldOffset(0x23)]
    [Source("set when the block is registered with CSEnvMapManager, cleared when removed")]
    public bool HasEnvMapEntry;

    /// <summary>Frames the block has been ready, counted up to 3.</summary>
    [FieldOffset(0x24)]
    [Source("update adds 1 while IsReady is set and stops when IsReadyForFrames is set")]
    public int ReadyFrameCount;

    [FieldOffset(0x28)]
    public Vector4 Unk_28;

    [FieldOffset(0x38)]
    public Vector4 Unk_38;

    [FieldOffset(0x48)]
    public Vector4 Unk_48;

    [FieldOffset(0x58)]
    public Vector4 Unk_58;

    /// <summary>Display groups shown now, one bit each.</summary>
    [FieldOffset(0x68)]
    [Source("tested against each piece's MSB display groups")]
    public fixed uint DisplayMask[8];

    /// <summary>Display groups of the previous update.</summary>
    [FieldOffset(0x88)]
    [Source("update copies the display mask here")]
    public fixed uint PreviousDisplayMask[8];

    [FieldOffset(0xA8)]
    public Vector4 Unk_A8;

    [FieldOffset(0xB8)]
    public Vector4 Unk_B8;

    [FieldOffset(0xC8)]
    public Vector4 Unk_C8;

    [FieldOffset(0xD8)]
    public Vector4 Unk_D8;

    /// <summary>Number of map pieces.</summary>
    [FieldOffset(0xE8)]
    [Source("counts the array after it")]
    public int MapPieceCount;

    /// <summary>Array of the block's map pieces.</summary>
    [FieldOffset(0xF0)]
    [Source("MapIns entries of 0x2B0 bytes")]
    public nint MapPieces;

    /// <summary>Number of map pieces in the second array.</summary>
    [FieldOffset(0xF8)]
    [Source("counts the array after it")]
    public int ExtraMapPieceCount;

    /// <summary>Second array of map pieces.</summary>
    [FieldOffset(0x100)]
    [Source("MapIns entries of 0x2B0 bytes")]
    public nint ExtraMapPieces;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Array of pointers to all map pieces.</summary>
    [FieldOffset(0x128)]
    [Source("update looks pieces up in it by index")]
    public nint MapPiecePointers;

    /// <summary>Indices of the active map pieces.</summary>
    [FieldOffset(0x130)]
    [Source("update walks it and uses each entry as a piece index")]
    public nint ActiveIndices;

    /// <summary>Number of active map pieces.</summary>
    [FieldOffset(0x138)]
    [Source("counts the active index array")]
    public int ActiveCount;

    /// <summary>Room in the active index array.</summary>
    [FieldOffset(0x13C)]
    [Source("limit of the active index array")]
    public int ActiveCapacity;

    /// <summary>Map pieces still loading.</summary>
    [FieldOffset(0x140)]
    [Source("update counts pieces still loading, IsReady needs 0")]
    public int LoadingCount;

    /// <summary>Map pieces that should be shown.</summary>
    [FieldOffset(0x144)]
    [Source("update counts pieces that should show")]
    public int WantedCount;

    /// <summary>Map pieces that are not finished.</summary>
    [FieldOffset(0x148)]
    [Source("update counts the pieces that are not finished")]
    public int UnfinishedCount;

    /// <summary>Shown map pieces that finished loading.</summary>
    [FieldOffset(0x14C)]
    [Source("update counts wanted pieces that are finished, IsReady compares it with the wanted count")]
    public int WantedFinishedCount;

    [FieldOffset(0x154)]
    public float Unk_154;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>Light region the block's light entries were made for.</summary>
    [FieldOffset(0x17C)]
    [Source("compared with the GD region in use, row of MapGdRegionInfoParam")]
    public int GdRegionId;

    [FieldOffset(0x180)]
    public byte Unk_180;

    [FieldOffset(0x181)]
    public byte Unk_181;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>The block is fading in or out.</summary>
    [FieldOffset(0x1F3)]
    [Source("update starts and ends it with the fade time")]
    public bool IsFading;

    /// <summary>Seconds left of the block's fade.</summary>
    [FieldOffset(0x1F4)]
    [Source("starts at 1.5 and is counted down")]
    public float FadeTimeLeft;

    [FieldOffset(0x1F8)]
    public float Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;
}
