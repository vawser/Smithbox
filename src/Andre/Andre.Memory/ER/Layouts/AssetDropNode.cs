using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x50. It has no vtable, so the game doesn't tell its name. An item given by an asset.</summary>
[GameClass("CS::MapItemManImpl+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct AssetDropNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public AssetDropNode* Next;

    [FieldOffset(0x8)]
    [Source("used when an item is taken out of the list")]
    public AssetDropNode* Previous;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextAssetDropNumber when the item is created")]
    public int ItemHandle;

    /// <summary>Handle of the asset that gave the item.</summary>
    [FieldOffset(0x30)]
    [Source("compared with the asset's handle on lookup")]
    public long OwnerHandle;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
