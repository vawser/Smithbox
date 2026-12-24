using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSGamePresenceMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGamePresenceMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSGamePresenceMan
{
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
