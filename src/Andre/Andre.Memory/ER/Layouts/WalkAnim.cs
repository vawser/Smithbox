using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WalkAnim. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WalkAnim", Vtable = 0x2A31470)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct WalkAnim
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x54)]
    public uint Unk_54;
}
