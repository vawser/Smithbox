using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMovieIns</summary>
[GameClass("NS_SPRJ::CSMovieIns", Vtable = 0x2BBD018, Size = 0x5E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E8)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSMovieIns Base;

    /// <summary>Texture that shows the current picture</summary>
    [FieldOffset(0xA8)]
    [Source("created in the constructor and registered as \"SYSTEX_MOVIE\"")]
    public CSMovieGxTexture* Texture;

    /// <summary>Resource under which the picture can be found by name</summary>
    [FieldOffset(0xB0)]
    [Source("asserted as m_texResCap in 1161580; 1161920 releases it")]
    public nint TextureResource;

    /// <summary>Decodes and plays the movie file</summary>
    [FieldOffset(0xB8)]
    [Source("asserted as m_mvMoviePlayer; 1162E50 creates it with 1DD82E0, 1DD8350 releases it")]
    public nint MoviePlayer;

    /// <summary>Start of the text with the path of the movie</summary>
    [FieldOffset(0xC0)]
    [Source("115F550 builds the path movie:/ with .bk2 at the end; 1162AB0 stores it in this string")]
    public nint FilePath;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Timed events of this movie, such as subtitles, 0 = none</summary>
    [FieldOffset(0xF0)]
    [Source("115F550 finds it by 25E59D0; 1163E90 plays its events")]
    public nint TimeActEntry;

    /// <summary>Volume of the movie</summary>
    [FieldOffset(0xF8)]
    [Source("115F480 multiplies the volume it is given with the music volume of SoundMan (92DFA0); 1162AB0 stores it")]
    public float Volume;

    /// <summary>Audio tracks to play: 0 surround, 1 stereo</summary>
    [FieldOffset(0x100)]
    [Source("115F860 sets 1 when the game has at most two speakers; 1162E50 then picks one track instead of four")]
    public int AudioTrackMode;

    /// <summary>Language of the movie's sound; the file has five tracks for each</summary>
    [FieldOffset(0x104)]
    [Source("115F860 gives the voice language; 1162E50 multiplies it with 5 to find the first track")]
    public int AudioLanguage;

    [FieldOffset(0x108)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSMovieIns EzUpdateTask_SprjEzRabbitTask_CSMovieIns;

    /// <summary>Whether a movie was started</summary>
    [FieldOffset(0x138)]
    [Source("1162AB0 sets it and refuses a second movie while it is set")]
    public bool IsPlayRequested;

    /// <summary>Whether the movie should end</summary>
    [FieldOffset(0x139)]
    [Source("1162B80 sets it when a movie is running; 1163220 ends the movie")]
    public bool IsStopRequested;

    /// <summary>Whether the movie is paused</summary>
    [FieldOffset(0x13A)]
    [Source("1163220 passes the change to the player and copies +13B into it")]
    public bool IsPaused;

    /// <summary>Whether the movie should be paused</summary>
    [FieldOffset(0x13B)]
    [Source("1163220 compares it with +13A")]
    public bool IsPauseRequested;

    /// <summary>Whether at least one frame was played</summary>
    [FieldOffset(0x13C)]
    [Source("1163220 sets it after the first frame and ends the movie only when it is set")]
    public bool HasPlayed;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 132690.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;
}
