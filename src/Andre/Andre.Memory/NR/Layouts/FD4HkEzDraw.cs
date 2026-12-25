using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4HkEzDraw</summary>
[GameClass("FD4::FD4HkEzDraw", Vtable = 0x2C96FA8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4HkEzDraw
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of virtual 8 of CS::CSEzDraw; points to an object: reads its +28 (UInt8); passed as r8 to virtual 10 of CS::CSEzDraw.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Two buffers of drawing commands: one is filled while the other is drawn</summary>
    [FieldOffset(0x10)]
    [Source("27D1020 creates two; 27D2640 deletes both")]
    public fixed ulong DrawBuffers[2];

    /// <summary>Which of the two buffers is being filled</summary>
    [FieldOffset(0x20)]
    [Source("27D2470 switches it between 0 and 1; all draw calls index DrawBuffers with it")]
    public int CurrentBuffer;
}
