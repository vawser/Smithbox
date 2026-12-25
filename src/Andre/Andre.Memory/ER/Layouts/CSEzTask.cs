using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzTask</summary>
[GameClass("CS::CSEzTask", Vtable = 0x2C06B50, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSEzTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to EB4DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
