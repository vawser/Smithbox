using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLNW2D::ServiceImpl</summary>
[GameClass("DLNW2D::ServiceImpl", Vtable = 0x2EB4478, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ServiceImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
