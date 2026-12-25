using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgCtlIns</summary>
[GameClass("CS::CSFgCtlIns", Vtable = 0x29D30D8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSFgCtlIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1E40E0; passed as rdx to 1110C0; passed as rcx to E1D770.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
