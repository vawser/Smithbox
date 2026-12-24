using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EzChildStepBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzChildStepBase", Vtable = 0x2A54D58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStepBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
