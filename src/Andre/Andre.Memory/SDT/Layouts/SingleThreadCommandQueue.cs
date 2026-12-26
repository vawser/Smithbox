using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::Render::SingleThreadCommandQueue</summary>
[GameClass("Scaleform::Render::SingleThreadCommandQueue", Vtable = 0x2BA4010, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SingleThreadCommandQueue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +50 (UInt32); points to an object: calls its virtual 128.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
