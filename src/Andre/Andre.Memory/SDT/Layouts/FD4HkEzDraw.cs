using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4HkEzDraw</summary>
[GameClass("FD4::FD4HkEzDraw", Vtable = 0x2B69960, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4HkEzDraw
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of virtual 8 of NS_SPRJ::SprjEzDraw; passed as r8 to virtual 10 of NS_SPRJ::SprjEzDraw; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Two buffers of drawing commands: one is filled while the other is drawn</summary>
    [FieldOffset(0x10)]
    [Source("25D9E90 creates two; 25DAF40 deletes both")]
    public fixed ulong DrawBuffers[2];

    /// <summary>Which of the two buffers is being filled</summary>
    [FieldOffset(0x20)]
    [Source("25DAEC0 switches it between 0 and 1 and empties that buffer; 25DAE20 writes to the buffer it names, 25DAE40 draws the other")]
    public int CurrentBuffer;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;
}
