using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieImp. Plays the pre-rendered movies</summary>
[GameClass("CS::CSMovieImp", Vtable = 0x2BE40D8, Size = 0x58)]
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

    /// <summary>Movie player while a movie runs, 0 = no movie</summary>
    [FieldOffset(0x40)]
    [Source("set to +38 when E22800 starts a movie; E227E0 tests it")]
    public nint PlayingMovie;
}
