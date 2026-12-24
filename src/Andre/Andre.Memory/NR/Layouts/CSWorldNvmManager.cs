using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found. Holds the navmeshes of the loaded maps and what the AI's path search needs around them.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7350)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x6DF0)]
    public ulong Unk_6DF0;

    [FieldOffset(0x6DF8)]
    [Source("constructor builds that many CSWorldAreaNvm")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x30 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x6E00)]
    [Source("constructor builds CSWorldAreaNvm here")]
    public CSWorldAreaNvm* Areas;

    [FieldOffset(0x6E08)]
    [Source("constructor and destructor loops")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0xD0 bytes, one for each map block.</summary>
    [FieldOffset(0x6E10)]
    [Source("constructor builds 0xD0 byte entries here")]
    public nint Blocks;

    [FieldOffset(0x6E18)]
    [Source("constructor builds that many CSWorldGridAreaNvm")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x38 bytes, one for each open world area.</summary>
    [FieldOffset(0x6E20)]
    [Source("constructor builds CSWorldGridAreaNvm here")]
    public CSWorldGridAreaNvm* GridAreas;

    /// <summary>How many entries of the pointer list after it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x6E28)]
    [Source("constructor adds 1 for every area and grid area it lists at 6E30")]
    public int AllAreaCount;

    [FieldOffset(0x6E30)]
    public ulong Unk_6E30;

    [FieldOffset(0x6F20)]
    public ulong Unk_6F20;

    /// <summary>Array of 512 navmesh instances of 0x860 bytes; no more can be loaded at once.</summary>
    [FieldOffset(0x6F28)]
    [Source("same use as in ER, function D79530")]
    public nint NavimeshPool;

    /// <summary>Points to a CS::CSObjActCtrl</summary>
    [FieldOffset(0x6F30)]
    [Source("constructor makes a CSObjActCtrl")]
    public nint ObjActCtrl;

    /// <summary>Points to a CS::CSNvmPhysicsListener</summary>
    [FieldOffset(0x6F38)]
    [Source("constructor makes a CSNvmPhysicsListener and registers it with CSHkAiWorld")]
    public nint PhysicsListener;

    /// <summary>Index of the navmesh instance that was handed out last, 0 to 511.</summary>
    [FieldOffset(0x6F40)]
    [Source("D79530 searches the pool from the entry after it")]
    public int LastPoolIndex;

    /// <summary>How many times longer a path over lava counts for characters that avoid it; 8 by default.</summary>
    [FieldOffset(0x6F44)]
    [Source("28F300 multiplies the length of a lava face by it")]
    public float LavaCostMultiplier;

    [FieldOffset(0x6F48)]
    public float Unk_6F48;

    [FieldOffset(0x6F4C)]
    public uint Unk_6F4C;

    [FieldOffset(0x6F60)]
    public ulong Unk_6F60;

    [FieldOffset(0x6F70)]
    public ulong Unk_6F70;

    [FieldOffset(0x6FC8)]
    public byte Unk_6FC8;

    [FieldOffset(0x7034)]
    public uint Unk_7034;

    [FieldOffset(0x7288)]
    public ulong Unk_7288;

    [FieldOffset(0x7290)]
    public ulong Unk_7290;

    [FieldOffset(0x72A0)]
    public ulong Unk_72A0;

    [FieldOffset(0x72A8)]
    public byte Unk_72A8;

    [FieldOffset(0x72E8)]
    public ulong Unk_72E8;

    [FieldOffset(0x72F0)]
    public ulong Unk_72F0;

    [FieldOffset(0x72F8)]
    public ulong Unk_72F8;

    [FieldOffset(0x7310)]
    public ulong Unk_7310;

    [FieldOffset(0x7318)]
    public ulong Unk_7318;

    [FieldOffset(0x7320)]
    public ulong Unk_7320;

    [FieldOffset(0x7340)]
    public ulong Unk_7340;

    [FieldOffset(0x7348)]
    public ulong Unk_7348;
}
