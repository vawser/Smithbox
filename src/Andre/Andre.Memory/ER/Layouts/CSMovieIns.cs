using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieIns</summary>
[GameClass("CS::CSMovieIns", Vtable = 0x2BE4CB8, Size = 0x5E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E8)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSMovieIns Base;

    /// <summary>Texture the movie is drawn to</summary>
    [FieldOffset(0xA8)]
    [Source("created in the constructor and registered as \"SYSTEX_MOVIE\"")]
    public CSMovieGxTexture* Texture;

    /// <summary>Not named yet. Seen: set to the result of 1E96E0; passed as rdx to B82F10; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: passed as rcx to 1E86E80; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Start of the text with the path of the movie</summary>
    [FieldOffset(0xC0)]
    [Source("string set from the path movie:/%08d.bk2 in E244F0")]
    public nint FilePath;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Volume of the movie</summary>
    [FieldOffset(0xF0)]
    [Source("E22800 passes its own factor times the master and category volumes of MoWwiseMan (DA9DC0)")]
    public float Volume;

    [FieldOffset(0x100)]
    public CSEzUpdateTask_CSEzRabbitTask_CSMovieIns EzUpdateTask_CSEzRabbitTask_CSMovieIns;

    /// <summary>Whether a movie was started</summary>
    [FieldOffset(0x130)]
    [Source("set by E244F0, which refuses a second movie while it is set")]
    public bool IsPlayRequested;

    /// <summary>Whether the movie should end</summary>
    [FieldOffset(0x131)]
    [Source("set by E245B0 when a movie is running")]
    public bool IsStopRequested;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1533D0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to E1D770.</summary>
    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;
}
