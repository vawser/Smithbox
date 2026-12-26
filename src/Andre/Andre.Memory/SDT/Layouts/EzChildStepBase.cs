using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EzChildStepBase</summary>
[GameClass("NS_SPRJ::EzChildStepBase", Vtable = 0x2A54D58, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EzChildStepBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 11DF320; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
