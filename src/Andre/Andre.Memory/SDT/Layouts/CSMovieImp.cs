using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMovieImp</summary>
[GameClass("NS_SPRJ::CSMovieImp", Vtable = 0x2BBC0A0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSMovieImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSMovieImp;

    [FieldOffset(0x28)]
    public CSMovieImp* Unk_28;

    [FieldOffset(0x38)]
    public CSMovieIns* MovieIns;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public CSMovieIns* MovieIns_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ushort Unk_60;
}
