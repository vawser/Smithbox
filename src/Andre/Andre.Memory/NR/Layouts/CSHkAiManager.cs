using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSHkAiManager
{
    /// <summary>The Havok AI world: navmesh queries and path search.</summary>
    [FieldOffset(0x20)]
    [Source("constructor makes a CSHkAiWorld")]
    public CSHkAiWorld* HkAiWorld;

    /// <summary>Not named yet. Seen: passed as rcx to 25A878; passed as rcx to 518B13; passed as rcx to 1719DDD.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
