using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockMap. The map pieces of one map block</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2C37230, Size = 0x1F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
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
    [Source("76B2E0 builds it from the block info, one byte each for area, block, region and index")]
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
    [Source("76BB90 sets it when the frame count beside it goes above 2")]
    public bool IsReadyForFrames;

    /// <summary>Map pieces appear at once, without a fade.</summary>
    [FieldOffset(0x1F)]
    [Source("update skips the fade code when it is set")]
    public bool DisablesFade;

    /// <summary>The block is registered with the environment map manager.</summary>
    [FieldOffset(0x21)]
    [Source("7700A0 clears it after the block's entry is taken out of the environment map manager")]
    public bool HasEnvMapEntry;

    /// <summary>Frames the block has been ready, counted up to 3.</summary>
    [FieldOffset(0x24)]
    [Source("update adds 1 while IsReady is set and stops when IsReadyForFrames is set")]
    public int ReadyFrameCount;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x39)]
    public byte Unk_39;

    [FieldOffset(0x3A)]
    public byte Unk_3A;

    [FieldOffset(0x3B)]
    public byte Unk_3B;

    [FieldOffset(0x3C)]
    public byte Unk_3C;

    [FieldOffset(0x3D)]
    public byte Unk_3D;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    /// <summary>Display groups shown now, one bit each.</summary>
    [FieldOffset(0x68)]
    [Source("tested against each piece's MSB display groups")]
    public fixed uint DisplayMask[8];

    /// <summary>Display groups of the previous update.</summary>
    [FieldOffset(0x88)]
    [Source("update copies the display mask here")]
    public fixed uint PreviousDisplayMask[8];

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xAC)]
    public uint Unk_AC;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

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

    /// <summary>Array of pointers to the map pieces, used through the active indices.</summary>
    [FieldOffset(0x128)]
    [Source("freed by 76BAA0 with the pool of MapIns pointers it is part of")]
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

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>The block is fading in or out.</summary>
    [FieldOffset(0x1CB)]
    [Source("update starts and ends it with the fade time")]
    public bool IsFading;

    /// <summary>Seconds left of the block's fade.</summary>
    [FieldOffset(0x1CC)]
    [Source("inferred: 76C780 clears it with the fading flag, the same function as in ER where it counts down from 1.5; the countdown itself was not found")]
    public float FadeTimeLeft;
}
