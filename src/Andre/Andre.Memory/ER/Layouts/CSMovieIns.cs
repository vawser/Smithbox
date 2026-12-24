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

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Start of the text with the path of the movie</summary>
    [FieldOffset(0xC0)]
    [Source("string set from the path movie:/%08d.bk2 in E244F0")]
    public nint FilePath;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Volume of the movie</summary>
    [FieldOffset(0xF0)]
    [Source("E22800 passes its own factor times the master and category volumes of MoWwiseMan (DA9DC0)")]
    public float Volume;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint EzUpdateTask_CSEzRabbitTask_CSMovieIns;

    [FieldOffset(0x120)]
    public CSMovieIns* Unk_120;

    /// <summary>Whether a movie was started</summary>
    [FieldOffset(0x130)]
    [Source("set by E244F0, which refuses a second movie while it is set")]
    public bool IsPlayRequested;

    /// <summary>Whether the movie should end</summary>
    [FieldOffset(0x131)]
    [Source("set by E245B0 when a movie is running")]
    public bool IsStopRequested;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;
}
