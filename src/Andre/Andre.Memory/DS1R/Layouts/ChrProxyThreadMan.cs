using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ChrProxyThreadMan</summary>
[GameClass("NS_FRPG::ChrProxyThreadMan", Vtable = 0x1321570, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct ChrProxyThreadMan
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x48)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x58)]
    public DLNonCopyable DLNonCopyable_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
