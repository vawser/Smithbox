using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBlockPlayerListImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBlockPlayerListImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSBlockPlayerListImp
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSBlockPlayerListImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>1 starting, 2 ready, 3 and up failed</summary>
    [FieldOffset(0x28)]
    [Source("online check 14F0F70 needs 2 here, 14F0CB0 waits while it is 0 or 1")]
    public int BlockListServiceState;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
