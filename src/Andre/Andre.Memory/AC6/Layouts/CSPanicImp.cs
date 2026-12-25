using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPanicImp</summary>
[GameClass("CS::CSPanicImp", Vtable = 0x3B2DD78, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct CSPanicImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLTX::DLCodedStr&lt;1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint DLCodedStr_1;

    /// <summary>Not named yet. Seen: returned by 16967E0 virtual CS::CSPanicImp[18].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
