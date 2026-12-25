using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiPathFindingInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPathFindingInfo")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSHkAiPathFindingInfo
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>
    /// Input of the Havok path search<br/>
    /// Points to a hkaiPathfindingUtil::FindPathInput<br/>
    /// </summary>
    [FieldOffset(0x50)]
    [Source("140A870 returns it to the path searches 13F36D0 and 13F4E40")]
    public nint Input;

    /// <summary>Points to a hkaiVolumePathfindingUtil::FindPathInput</summary>
    [FieldOffset(0x58)]
    public nint FindPathInput;

    /// <summary>Not named yet. Seen: copied to hkaiPathfindingUtil::FindPathInput+C0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: copied to hkaiPathfindingUtil::FindPathInput+C8.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to hkaiVolumePathfindingUtil::FindPathInput+B0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: copied to hkaiVolumePathfindingUtil::FindPathInput+B8; returned by 140A9B0; asked for through 140A9B0 by 13F6500.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
