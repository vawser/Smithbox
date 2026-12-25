using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMovieImp. Plays the pre-rendered movies</summary>
[GameClass("CS::CSMovieImp", Vtable = 0x2CC8448, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEzUpdateTask_CSEzRabbitTask_CSMovieImp EzUpdateTask_CSEzRabbitTask_CSMovieImp;

    /// <summary>The movie player</summary>
    [FieldOffset(0x38)]
    [Source("created with the texture name \"SYSTEX_MOVIE\"")]
    public CSMovieIns* Movie;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; copied to another object.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Movie player while a movie runs, 0 = no movie</summary>
    [FieldOffset(0x48)]
    [Source("F67C23 sets it to +38 when a movie starts; F67AE0 tests it")]
    public CSMovieIns* PlayingMovie;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x54)]
    public byte Unk_54;
}
