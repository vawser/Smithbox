using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::EzChildStepBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzChildStepBase", Vtable = 0x29B9FB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStepBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
