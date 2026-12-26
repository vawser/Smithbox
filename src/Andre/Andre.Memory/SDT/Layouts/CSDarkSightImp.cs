using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDarkSightImp. Its size isn't known: the struct ends at the last field found. Areas in the dark in which characters can be seen fully; C0C170 tells whether a point is inside one</summary>
[GameClass("NS_SPRJ::CSDarkSightImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB1)]
public unsafe struct CSDarkSightImp
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Head node of the map from a map block to its areas (cylinders, boxes and spheres).</summary>
    [FieldOffset(0x8)]
    [Source("C0BF20 fills it from the map, C0C2D0 clears it for one block; debug text \"map areas\"")]
    public nint MapRegions;

    /// <summary>Number of map blocks in MapRegions.</summary>
    [FieldOffset(0x10)]
    [Source("debug text prints it")]
    public ulong MapRegionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C09E50.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Head node of the list of areas around characters with such a SpEffect.</summary>
    [FieldOffset(0x20)]
    [Source("C0BE40 adds one for SpEffectParam.antiDarkSightRadius; debug text \"managed areas\"")]
    public nint SpEffectRegions;

    [FieldOffset(0x28)]
    [Source("debug text prints it")]
    public ulong SpEffectRegionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C0C440.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Head node of the list of areas that are about to be removed.</summary>
    [FieldOffset(0x38)]
    [Source("C0BDA0 adds to it and starts the task")]
    public nint RemovedRegions;

    [FieldOffset(0x40)]
    [Source("size of the list at 38")]
    public ulong RemovedRegionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Head node of the list of areas that last for one update.</summary>
    [FieldOffset(0x50)]
    [Source("debug text \"one-shot areas\"")]
    public nint OneShotRegions;

    [FieldOffset(0x58)]
    [Source("debug text prints it")]
    public ulong OneShotRegionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSDarkSightImp EzUpdateTask_SprjEzRabbitTask_CSDarkSightImp;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 25DD590; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>A debug menu draws the areas.</summary>
    [FieldOffset(0xB0)]
    [Source("debug text \"show the areas\"")]
    public bool AreRegionsDrawn;
}
