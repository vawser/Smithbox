using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGuiManagerImp</summary>
[GameClass("NS_SPRJ::SprjGuiManagerImp", Vtable = 0x2B4E4B8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjGuiManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public SprjGuiManager_18* Unk_18;

    [FieldOffset(0x28)]
    public byte Unk_28;
}
