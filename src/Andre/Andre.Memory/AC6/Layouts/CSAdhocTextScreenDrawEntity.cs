using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAdhocTextScreenDrawEntity</summary>
[GameClass("CS::CSAdhocTextScreenDrawEntity", Vtable = 0x3A9C228, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSAdhocTextScreenDrawEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4524A9.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
