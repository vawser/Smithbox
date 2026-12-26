using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMovieImp. Plays the pre-rendered movies</summary>
[GameClass("NS_SPRJ::CSMovieImp", Vtable = 0x2BBC0A0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSMovieImp EzUpdateTask_SprjEzRabbitTask_CSMovieImp;

    /// <summary>The movie player</summary>
    [FieldOffset(0x38)]
    [Source("created with the texture name \"SYSTEX_MOVIE\" (1163770)")]
    public CSMovieIns* Movie;

    /// <summary>Timed events of the movies, such as subtitles</summary>
    [FieldOffset(0x40)]
    [Source("asserted as m_movtaeTimeActDat; 115F550 finds the movie's entry in it by 25E59D0")]
    public nint MovieTimeActData;

    /// <summary>Movie player that plays now, 0 = none</summary>
    [FieldOffset(0x48)]
    [Source("115F480 sets it to Movie; 115F460 tests it")]
    public CSMovieIns* PlayingMovie;

    /// <summary>Debug: menu of the movies</summary>
    [FieldOffset(0x50)]
    [Source("the menu MOVIE")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ushort Unk_60;

    /// <summary>Debug: whether movies fill the screen</summary>
    [FieldOffset(0x62)]
    [Source("debug menu switch for the full screen")]
    public bool IsFullscreen;
}
