using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPairAnimNode. Its size isn't known: the struct ends at the last field found. One character's half of a throw or a ride</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x2A4DBF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSPairAnimNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character this half belongs to</summary>
    [FieldOffset(0x10)]
    [Source("getter 4F0A20 returns it and the ride code reads its modules")]
    public ChrIns* Owner;

    /// <summary>Handle of the other character of the pair</summary>
    [FieldOffset(0x18)]
    [Source("getter 4F0A60 looks the character with this handle up")]
    public ulong PartnerHandle;

    [FieldOffset(0x40)]
    public uint Unk_40;
}
