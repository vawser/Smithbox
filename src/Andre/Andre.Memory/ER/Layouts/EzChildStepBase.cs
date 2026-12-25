using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStepBase</summary>
[GameClass("CS::EzChildStepBase", Vtable = 0x29EC850, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EzChildStepBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to EB53C0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
