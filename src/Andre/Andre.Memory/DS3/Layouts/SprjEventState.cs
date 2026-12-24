using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjEventState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjEventState")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3)]
public unsafe struct SprjEventState
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x2)]
    public byte Unk_2;
}
