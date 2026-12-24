using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::ArrayMenuWindowJob</summary>
[GameClass("AppMenu::ArrayMenuWindowJob", Vtable = 0x2AF36B8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct ArrayMenuWindowJob
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
