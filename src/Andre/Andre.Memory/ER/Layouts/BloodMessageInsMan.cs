using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::BloodMessageInsMan. Makes and lists messages on the ground of one kind</summary>
[GameClass("CS::BloodMessageInsMan", Vtable = 0x29CDE68, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct BloodMessageInsMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First message of the chain</summary>
    [FieldOffset(0x10)]
    [Source("1B96B0 adds a new message at the end of the chain; 1B9C20 walks and frees it")]
    public BloodMessageIns* MessagesHead;

    [FieldOffset(0x28)]
    public CSDisplayGhost* DisplayGhost;

    /// <summary>Not named yet. Seen: compared with CS::BloodMessageInsMan+10 MessagesHead; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;
}
