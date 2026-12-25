using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformSwfPlayer</summary>
[GameClass("CS::CSScaleformSwfPlayer", Vtable = 0x2CB4520, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScaleformSwfPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual C0; tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
