using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldPlayAreaManagerImp points to at 0x440. It has no vtable, so the game doesn't tell its name. Moves, shows and hides the giant assets that stand around the map (PlayAreaGiantAssetCtrlParam).</summary>
[GameClass("CS::WorldPlayAreaManagerImp+440", Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct PlayAreaGiantAssetControl
{
    /// <summary>Row 0 of PlayAreaGiantAssetCtrlParam.</summary>
    [FieldOffset(0x0)]
    [Source("653BE0 reads moveSpeed and activeRange from it")]
    public nint Param;

    /// <summary>The assets are shown and move. False on Day 2, during the change of day and with the fixed area.</summary>
    [FieldOffset(0x15)]
    [Source("653BE0 works it out, sets the display state of all assets to 4 (shown) or 1 when it changes and moves nothing while it is false")]
    public bool IsShown;

    /// <summary>All giant assets, 0x30 bytes each; each entry starts with the number of the asset.</summary>
    [FieldOffset(0x28)]
    [Source("6533B0 adds every giant asset, 653BE0 and 6536E0 show or hide them")]
    public nint AssetsBegin;

    [FieldOffset(0x30)]
    [Source("end of the vector that starts at AssetsBegin")]
    public nint AssetsEnd;

    /// <summary>Copies of the entries of the assets that move, 0x30 bytes each.</summary>
    [FieldOffset(0x48)]
    [Source("6533B0 adds the assets of the first range of models, 653BE0 moves them with the time")]
    public nint MovingAssetsBegin;

    [FieldOffset(0x50)]
    [Source("end of the vector that starts at MovingAssetsBegin")]
    public nint MovingAssetsEnd;

    /// <summary>Copies of the entries of the assets that stay in place, 0x30 bytes each.</summary>
    [FieldOffset(0x68)]
    [Source("6533B0 adds the assets of the second range of models, 653BE0 only updates their look")]
    public nint StillAssetsBegin;

    [FieldOffset(0x70)]
    [Source("end of the vector that starts at StillAssetsBegin")]
    public nint StillAssetsEnd;
}
