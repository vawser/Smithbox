using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLMOW::MOGameObject</summary>
[GameClass("DLMOW::MOGameObject", Vtable = 0x3147F48, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct MOGameObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rdx to 2228B30; set to DLMOW::MOGameObject+58; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
