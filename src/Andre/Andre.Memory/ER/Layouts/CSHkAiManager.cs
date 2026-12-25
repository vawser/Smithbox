using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSHkAiManager
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The Havok AI world: navmesh queries and path search.</summary>
    [FieldOffset(0x20)]
    [Source("constructor makes a CSHkAiWorld")]
    public CSHkAiWorld* HkAiWorld;

    /// <summary>Not named yet. Seen: passed as r8 to BDDD60 sets up or destroys CS::CSHkAiWorld.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 1684500; passed as rcx to 5BF4CF8; passed as rcx to BDFE36.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
