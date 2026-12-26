using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldMapManImp. Holds the map pieces of every loaded map block</summary>
[GameClass("NS_SPRJ::WorldMapManImp", Vtable = 0x29E4818, Size = 0x2820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2820)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8626A0 stores its argument")]
    public WorldRes* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("8626A0 counts the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("8626A0 makes the WorldAreaMap entries")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("8626A0 counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("8626A0 makes WorldBlockMap entries of 128h bytes")]
    public nint Blocks;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x27D0)]
    [Source("8626A0 sets it with the list after it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of map piece models waiting to be reloaded.</summary>
    [FieldOffset(0x27D8)]
    [Source("864360 adds names, 863EC0 reloads them")]
    public nint ReloadModelNames;

    /// <summary>Number of models waiting to be reloaded.</summary>
    [FieldOffset(0x27E0)]
    [Source("863EC0 lowers it with every name it takes out")]
    public long ReloadModelCount;

    /// <summary>Seconds until the waiting models are reloaded.</summary>
    [FieldOffset(0x27E8)]
    [Source("864360 sets it to 10 when a model is added, 864150 counts it down")]
    public float ReloadTimer;

    [FieldOffset(0x27F0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;
}
