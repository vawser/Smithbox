using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMovieIns</summary>
[GameClass("CS::CSMovieIns", Vtable = 0x2CC8BB8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSMovieIns Base;

    /// <summary>Texture the movie is drawn to</summary>
    [FieldOffset(0xB0)]
    [Source("F68130 creates it (F67D60) and stores it at 5E1E36A")]
    public CSMovieGxTexture* Texture;

    /// <summary>Not named yet. Seen: passed as rcx to F6866C; tested for 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Start of the text with the path of the movie</summary>
    [FieldOffset(0xC8)]
    [Source("F69569 copies the path movie:/%08d.bk2 into the string here")]
    public nint FilePath;

    /// <summary>Volume of the movie</summary>
    [FieldOffset(0xF8)]
    [Source("F6959D stores the volume F67B10 made from its own factor and the volumes of MoWwiseManImp (EF0840)")]
    public float Volume;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 20 of CS::CSMovieIns.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Whether a movie was started</summary>
    [FieldOffset(0x138)]
    [Source("F695AC sets it; F69540 refuses a second movie while it is set")]
    public bool IsPlayRequested;

    /// <summary>Whether the movie should end</summary>
    [FieldOffset(0x139)]
    [Source("F695E0 sets it when a movie is running")]
    public bool IsStopRequested;
}
