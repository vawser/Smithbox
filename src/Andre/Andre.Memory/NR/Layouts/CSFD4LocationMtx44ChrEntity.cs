using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMtx44ChrEntity</summary>
[GameClass("CS::CSFD4LocationMtx44ChrEntity", Vtable = 0x2C8FA00, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFD4LocationMtx44ChrEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationMtx44Entity Base;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
