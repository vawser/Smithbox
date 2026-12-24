using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMovieImp. Plays the pre-rendered movies</summary>
[GameClass("CS::CSMovieImp", Vtable = 0x2CC8448, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint EzUpdateTask_CSEzRabbitTask_CSMovieImp;

    [FieldOffset(0x28)]
    public CSMovieImp* Unk_28;

    /// <summary>The movie player</summary>
    [FieldOffset(0x38)]
    [Source("created with the texture name \"SYSTEX_MOVIE\"")]
    public CSMovieIns* Movie;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Movie player while a movie runs, 0 = no movie</summary>
    [FieldOffset(0x48)]
    [Source("F67C23 sets it to +38 when a movie starts; F67AE0 tests it")]
    public CSMovieIns* PlayingMovie;

    [FieldOffset(0x54)]
    public byte Unk_54;
}
