using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMovieImp. Plays the pre-rendered movies</summary>
[GameClass("CS::CSMovieImp", Vtable = 0x3B4A188, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSEzRabbitTask, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint EzRabbitTask;

    /// <summary>Not named yet. Seen: set through 16ED800 to the result of 2923280, by 1682A50 step "CSSystemStep::STEP_Init_forBootPhase3"; set to argument rcx.</summary>
    [FieldOffset(0x28)]
    public CSMovieImp* Unk_28;

    /// <summary>Player of the main movie</summary>
    [FieldOffset(0x38)]
    [Source("16EE6C0 starts it with a movie and its volume")]
    public CSMovieIns* Movie;

    /// <summary>Not named yet. Seen: returned by 16EE3C0 virtual CS::CSMovieImp[18]; address passed as rcx to 303CC04.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Player of the movie that runs in sub slot 1, null = none</summary>
    [FieldOffset(0x58)]
    [Source("16EEAF0 puts the slot's player here when it starts it; 16EF3D0 clears it when it is done; 16EF340 stops the four slots of 28h bytes")]
    public CSMovieIns* SubMovie1;

    /// <summary>Player of the movie that runs in sub slot 2, null = none</summary>
    [FieldOffset(0x80)]
    [Source("16EEAF0, 16EF3D0 and 16EF340, second slot")]
    public CSMovieIns* SubMovie2;

    /// <summary>Player of the movie that runs in sub slot 3, null = none</summary>
    [FieldOffset(0xA8)]
    [Source("16EEAF0, 16EF3D0 and 16EF340, third slot")]
    public CSMovieIns* SubMovie3;

    /// <summary>Player of the movie that runs in sub slot 4, null = none</summary>
    [FieldOffset(0xD0)]
    [Source("16EEAF0, 16EF3D0 and 16EF340, fourth slot")]
    public CSMovieIns* SubMovie4;

    /// <summary>File that gives the name of each movie by its ID</summary>
    [FieldOffset(0xE0)]
    [Source("16EE7D0 finds the movie ID in it and builds \"movie:/%s%s.bk2\" from the entry")]
    public nint MovieTable;

    /// <summary>Player of the movie that runs, null = no movie</summary>
    [FieldOffset(0xF0)]
    [Source("16EE6C0 sets it to the player at +38; 16EF3D0 clears it when the movie is done; 16EE540 and 16EE560 test it")]
    public CSMovieIns* PlayingMovie;

    /// <summary>Movie that starts when the present one has stopped, -1 = none</summary>
    [FieldOffset(0xF8)]
    [Source("16EE7D0 keeps the ID here while another movie is being stopped; 16EF3D0 starts it when that one is done; 16EF2B0 sets -1 when all is stopped")]
    public int QueuedMovieId;

    /// <summary>Volume factor for the queued movie</summary>
    [FieldOffset(0xFC)]
    [Source("16EE7D0 keeps the volume factor with the ID; 16EF3D0 hands it on when it starts the movie")]
    public float QueuedVolumeFactor;

    /// <summary>Not named yet. Seen: passed as rcx to 11E9970; tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: passed as r9 to 11E9970.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Whether the file with the movie names should be loaded again</summary>
    [FieldOffset(0x138)]
    [Source("16EF3D0 drops the table at +E0, frees its file and sets +139; 16EE6C0 starts no movie while it is set")]
    public bool IsMovieTableReloadRequested;

    /// <summary>Whether the file with the movie names is still being loaded</summary>
    [FieldOffset(0x139)]
    [Source("16EF3D0 asks for the file and clears it when it stores the loaded table in +E0; 16EE6C0 starts no movie while it is set")]
    public bool IsMovieTableLoading;
}
