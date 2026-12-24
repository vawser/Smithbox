using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>DLKR::DLAllocator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLAllocator", Vtable = 0xEC2464)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct DLAllocator
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1C)]
    public uint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA4)]
    public uint Unk_A4;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0x13C)]
    public uint Unk_13C;

    [FieldOffset(0x18C)]
    public uint Unk_18C;
}
