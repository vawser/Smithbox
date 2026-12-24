using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFadeImp</summary>
[GameClass("CS::CSFadeImp", Vtable = 0x2B6F818, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFadeImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSFD4FadeSystem* CSFD4FadeSystem;
    [FieldOffset(0x10)] public CSFD4FadePlate* CSFD4FadePlate;
    [FieldOffset(0x58)] public byte Unk_58;
}
