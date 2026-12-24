using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NetLocalDebugBufferQueueImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::NetLocalDebugBufferQueueImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x570)]
public unsafe struct NetLocalDebugBufferQueueImp
{
    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x410)]
    public float Unk_410;

    [FieldOffset(0x414)]
    public uint Unk_414;

    [FieldOffset(0x418)]
    public uint Unk_418;

    [FieldOffset(0x41C)]
    public byte Unk_41C;

    [FieldOffset(0x420)]
    public uint Unk_420;

    [FieldOffset(0x428)]
    public DLNonCopyable DLNonCopyable;
}
