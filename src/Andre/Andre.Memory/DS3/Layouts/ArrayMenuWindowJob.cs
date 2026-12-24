using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>AppMenu::ArrayMenuWindowJob</summary>
[GameClass("AppMenu::ArrayMenuWindowJob", Vtable = 0x28E6500, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct ArrayMenuWindowJob
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
