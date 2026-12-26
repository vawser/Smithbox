using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLUT::DLReferenceCountObject</summary>
[GameClass("DLUT::DLReferenceCountObject", Vtable = 0x299FF38, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 1; points to an object: reads its +C8 (UInt64); points to an object: reads its +20 (UInt32).</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
