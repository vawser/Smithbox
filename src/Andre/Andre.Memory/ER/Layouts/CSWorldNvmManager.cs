using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found. Holds the navmeshes of the loaded maps and what the AI's path search needs around them.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9BE8)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x9690)]
    [Source("constructor argument, its counts size the three arrays below")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x9698)]
    [Source("constructor builds that many CSWorldAreaNvm")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x30 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x96A0)]
    [Source("constructor builds CSWorldAreaNvm here")]
    public CSWorldAreaNvm* Areas;

    [FieldOffset(0x96A8)]
    [Source("constructor and destructor loops")]
    public int BlockCount;

    /// <summary>
    /// Array of BlockCount entries of 0xC0 bytes, one for each map block.<br/>
    /// Points to a CS::CSWorldBlockNvm<br/>
    /// </summary>
    [FieldOffset(0x96B0)]
    [Source("constructor builds 0xC0 byte entries here")]
    public nint Blocks;

    [FieldOffset(0x96B8)]
    [Source("constructor builds that many CSWorldGridAreaNvm")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x38 bytes, one for each open world area.</summary>
    [FieldOffset(0x96C0)]
    [Source("constructor builds CSWorldGridAreaNvm here")]
    public CSWorldGridAreaNvm* GridAreas;

    /// <summary>How many entries of the pointer list after it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x96C8)]
    [Source("constructor adds 1 for every area and grid area it lists at 96D0")]
    public int AllAreaCount;

    [FieldOffset(0x96D0)]
    public ulong Unk_96D0;

    /// <summary>Array of 512 navmesh instances of 0x860 bytes; no more can be loaded at once.</summary>
    [FieldOffset(0x97E0)]
    [Source("C41440 allocates 512 entries of 0x860 bytes, C412B0 takes the next free one")]
    public nint NavimeshPool;

    [FieldOffset(0x97E8)]
    [Source("constructor makes a CSObjActCtrl")]
    public CSObjActCtrl* ObjActCtrl;

    [FieldOffset(0x97F0)]
    [Source("constructor makes a CSNvmPhysicsListener and registers it with CSHkAiWorld")]
    public CSNvmPhysicsListener* PhysicsListener;

    [FieldOffset(0x97F8)]
    [Source("constructor makes a CSCollectNearNaviMeshParts")]
    public CSCollectNearNaviMeshParts* NearNavimeshCollector;

    /// <summary>Index of the navmesh instance that was handed out last, 0 to 511.</summary>
    [FieldOffset(0x9800)]
    [Source("C412B0 searches the pool from the entry after it")]
    public int LastPoolIndex;

    /// <summary>How many times longer a path over lava counts for characters that avoid it; 8 by default.</summary>
    [FieldOffset(0x9804)]
    [Source("1402E1C70 multiplies the length of a lava face by it")]
    public float LavaCostMultiplier;

    [FieldOffset(0x9808)]
    public float Unk_9808;

    [FieldOffset(0x980C)]
    public uint Unk_980C;

    [FieldOffset(0x9810)]
    public ulong Unk_9810;

    [FieldOffset(0x9820)]
    public ulong Unk_9820;

    [FieldOffset(0x9838)]
    public ulong Unk_9838;

    [FieldOffset(0x9840)]
    public float Unk_9840;

    [FieldOffset(0x9844)]
    public float Unk_9844;

    [FieldOffset(0x9848)]
    public float Unk_9848;

    [FieldOffset(0x984C)]
    public float Unk_984C;

    [FieldOffset(0x9850)]
    public float Unk_9850;

    [FieldOffset(0x9854)]
    public float Unk_9854;

    [FieldOffset(0x9858)]
    public float Unk_9858;

    [FieldOffset(0x985C)]
    public float Unk_985C;

    [FieldOffset(0x9860)]
    public float Unk_9860;

    [FieldOffset(0x9864)]
    public float Unk_9864;

    [FieldOffset(0x9868)]
    public float Unk_9868;

    [FieldOffset(0x986C)]
    public float Unk_986C;

    [FieldOffset(0x9888)]
    public byte Unk_9888;

    [FieldOffset(0x98A0)]
    public ulong Unk_98A0;

    [FieldOffset(0x98A8)]
    public ulong Unk_98A8;

    [FieldOffset(0x98C4)]
    public byte Unk_98C4;

    [FieldOffset(0x98CE)]
    public byte Unk_98CE;

    [FieldOffset(0x9B48)]
    public ulong Unk_9B48;

    [FieldOffset(0x9B50)]
    public ulong Unk_9B50;

    [FieldOffset(0x9B60)]
    public ulong Unk_9B60;

    [FieldOffset(0x9B68)]
    public byte Unk_9B68;

    [FieldOffset(0x9BA8)]
    public ulong Unk_9BA8;

    [FieldOffset(0x9BB0)]
    public ulong Unk_9BB0;

    [FieldOffset(0x9BB8)]
    public ulong Unk_9BB8;

    [FieldOffset(0x9BD0)]
    public ulong Unk_9BD0;

    [FieldOffset(0x9BD8)]
    public ulong Unk_9BD8;

    [FieldOffset(0x9BE0)]
    public ulong Unk_9BE0;
}
