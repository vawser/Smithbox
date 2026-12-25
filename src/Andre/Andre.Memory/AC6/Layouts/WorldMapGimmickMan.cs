using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldMapGimmickMan. Its size isn't known: the struct ends at the last field found. Holds the gimmicks of every map area</summary>
[GameClass("CS::CSWorldMapGimmickMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5248)]
public unsafe struct WorldMapGimmickMan
{
    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); passed as rdx to 12092A0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to a calculation with the result of 300D8AC.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; returned by 366FD8A virtual CS::CSWorldMapGimmickMan[80].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Number of map areas with gimmicks.</summary>
    [FieldOffset(0x5238)]
    [Source("ABF9A0 and ABFC70 end their loops over the pointers after it with it")]
    public int AreaCount;

    /// <summary>First of the pointers to the gimmicks of each map area; the others follow it.</summary>
    [FieldOffset(0x5240)]
    [Source("first of the pointers that ABF9A0 and ABFC70 walk; ABF9A0 finds the area by its number at +8 of the entry")]
    public nint Areas;
}
