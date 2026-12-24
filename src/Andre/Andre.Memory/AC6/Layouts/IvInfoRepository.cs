using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>IvInfoRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("IvInfoRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
