using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehAnimEndAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehAnimEndAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHkBehAnimEndAdapterImplement
{
    /// <summary>Not named yet. Seen: passed as r8 to a function pointer; tested for 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
