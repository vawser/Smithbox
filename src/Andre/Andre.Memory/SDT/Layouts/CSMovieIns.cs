using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMovieIns</summary>
[GameClass("NS_SPRJ::CSMovieIns", Vtable = 0x2BBD018, Size = 0x5E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E8)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSMovieIns Base;

    /// <summary>Points to a NS_SPRJ::CSMovieGxTexture</summary>
    [FieldOffset(0xA8)]
    public nint MovieGxTexture;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSMovieIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x108)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSMovieIns;

    [FieldOffset(0x128)]
    public CSMovieIns* Unk_128;

    [FieldOffset(0x138)]
    public byte Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;
}
