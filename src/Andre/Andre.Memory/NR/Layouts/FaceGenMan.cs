using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FaceGenManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FaceGenManImp", Vtable = 0x2BDB038)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xC0)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint DLNonCopyable_F0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable_120;

    [FieldOffset(0x178)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
}
