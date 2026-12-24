using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetLocalDebugBufferQueueImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetLocalDebugBufferQueueImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x418)]
public unsafe struct NetLocalDebugBufferQueueImp
{
    [FieldOffset(0x410)]
    public float Unk_410;

    [FieldOffset(0x414)]
    public uint Unk_414;
}
