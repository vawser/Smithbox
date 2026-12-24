using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSMovieIns</summary>
[GameClass("NS_SPRJ::CSMovieIns", Vtable = 0x29A50D8, Size = 0x600)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x600)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSMovieIns Base;

    /// <summary>Points to a NS_SPRJ::CSMovieGxTexture</summary>
    [FieldOffset(0xB8)]
    public nint MovieGxTexture;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSMovieIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x118)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSMovieIns;

    [FieldOffset(0x138)]
    public CSMovieIns* Unk_138;

    [FieldOffset(0x148)]
    public byte Unk_148;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x168)]
    public nint DLAllocator;

    [FieldOffset(0x5B8)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x5F8)]
    public ulong Unk_5F8;
}
