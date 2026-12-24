using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPopupMenu</summary>
[GameClass("CS::CSPopupMenu", Vtable = 0x2ABCAC8, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct CSPopupMenu
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0x118)] public ulong Unk_118;

    /// <summary>Points to a CS::WorldMapTileBackReader</summary>
    [FieldOffset(0x160)] public nint WorldMapTileBackReader;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x178)] public uint Unk_178;
    [FieldOffset(0x180)] public uint Unk_180;
    [FieldOffset(0x1A0)] public uint Unk_1A0;
    [FieldOffset(0x1A4)] public uint Unk_1A4;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;

    /// <summary>Points to a CS::WorldMapTileBackReader</summary>
    [FieldOffset(0x1B8)] public nint WorldMapTileBackReader_1B8;
    [FieldOffset(0x1D8)] public ulong Unk_1D8;
    [FieldOffset(0x1E0)] public byte Unk_1E0;
    [FieldOffset(0x1E8)] public ulong Unk_1E8;

    /// <summary>Points to a CS::WorldMapTileBackReader</summary>
    [FieldOffset(0x1F0)] public nint WorldMapTileBackReader_1F0;
    [FieldOffset(0x218)] public ulong Unk_218;

    /// <summary>Points to a CS::WorldMapTileBackReader</summary>
    [FieldOffset(0x220)] public nint WorldMapTileBackReader_220;

    /// <summary>Points to a CS::WorldMapTileBackReader</summary>
    [FieldOffset(0x248)] public nint WorldMapTileBackReader_248;

    /// <summary>Points to a CS::WorldMapViewModel</summary>
    [FieldOffset(0x250)] public nint WorldMapViewModel;

    /// <summary>Points to a CS::GestureEquipViewModel</summary>
    [FieldOffset(0x258)] public nint GestureEquipViewModel;

    /// <summary>Points to a CS::MultiPlayViewModel</summary>
    [FieldOffset(0x260)] public nint MultiPlayViewModel;

    /// <summary>Points to a CS::KeywordViewModel</summary>
    [FieldOffset(0x268)] public nint KeywordViewModel;

    /// <summary>Points to a CS::NetworkViewModel</summary>
    [FieldOffset(0x270)] public nint NetworkViewModel;

    /// <summary>Points to a CS::MainTopViewModel</summary>
    [FieldOffset(0x278)] public nint MainTopViewModel;

    /// <summary>Points to a CS::CSTutorialViewModel</summary>
    [FieldOffset(0x280)] public nint TutorialViewModel;

    /// <summary>Points to a CS::MatchingViewModel</summary>
    [FieldOffset(0x288)] public nint MatchingViewModel;
    [FieldOffset(0x290)] public byte Unk_290;
    [FieldOffset(0x298)] public ulong Unk_298;
    [FieldOffset(0x2F8)] public ulong Unk_2F8;
    [FieldOffset(0x300)] public float Unk_300;
    [FieldOffset(0x304)] public float Unk_304;
    [FieldOffset(0x318)] public ulong Unk_318;
}
