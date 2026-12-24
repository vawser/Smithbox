using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLUT::DLReferenceCountObject</summary>
[GameClass("DLUT::DLReferenceCountObject", Vtable = 0x299FF38, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FD4Time FD4Time;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>vtable of an embedded DLIO::DLFileInputStream, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint DLFileInputStream;
}
