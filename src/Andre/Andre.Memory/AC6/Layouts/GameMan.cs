using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GameMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GameMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC0)]
public unsafe struct GameMan
{
    [FieldOffset(0xCBC)]
    [Source("world reload trace: a slot here makes the game load it")]
    public int LoadRequestSlot;
}
