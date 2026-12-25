using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4HkEzDraw</summary>
[GameClass("FD4::FD4HkEzDraw", Vtable = 0x3A9F7F8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4HkEzDraw
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of virtual 8 of CS::CSEzDraw; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Two buffers of drawing commands: one is filled while the other is drawn</summary>
    [FieldOffset(0x10)]
    [Source("321A6D0 creates two; 321BCF0 deletes both")]
    public fixed ulong DrawBuffers[2];

    /// <summary>Which of the two buffers is being filled</summary>
    [FieldOffset(0x20)]
    [Source("321BBF0 switches it between 0 and 1; all draw calls index DrawBuffers with it")]
    public int CurrentBuffer;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;
}
