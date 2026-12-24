using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSHkAiManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The Havok AI world: navmesh queries and path search.</summary>
    [FieldOffset(0x20)]
    [Source("constructor makes a CSHkAiWorld")]
    public CSHkAiWorld* HkAiWorld;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
