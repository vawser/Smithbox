using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMovieIns. Player of one movie</summary>
[GameClass("CS::CSMovieIns", Vtable = 0x3B4B438, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSMovieIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to D788D0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Texture the movie is drawn to</summary>
    [FieldOffset(0xB0)]
    [Source("created in the constructor 16F14F0 and registered with the texture name")]
    public CSMovieGxTexture* Texture;

    /// <summary>Not named yet. Seen: set to the result of C68B20; compared with 0; passed as rdx to 1359730.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: passed as rcx to 17CFC90; tested for 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Allocator of the text at FilePath</summary>
    [FieldOffset(0xC8)]
    [Source("head of the string at +D0; 16F18F0 frees the text with it")]
    public nint FilePathAllocator;

    /// <summary>Path of the movie file, the text itself when FilePathCapacity is below 8</summary>
    [FieldOffset(0xD0)]
    [Source("16F2F90 copies the path of the movie into the string; short paths are stored in place")]
    public nint FilePath;

    /// <summary>Letters in the path</summary>
    [FieldOffset(0xE0)]
    [Source("length of that string (16F18F0)")]
    public long FilePathLength;

    /// <summary>Letters that fit in the memory of the path</summary>
    [FieldOffset(0xE8)]
    [Source("16F18F0 frees the text only when it is 8 or more")]
    public long FilePathCapacity;

    /// <summary>Entry of the movie table for this movie</summary>
    [FieldOffset(0xF8)]
    [Source("16F2F90 stores the entry of the movie table")]
    public nint MovieInfo;

    /// <summary>Volume of the movie</summary>
    [FieldOffset(0x108)]
    [Source("16F2F90 stores it; 16EE6C0 passes its factor times the volume options")]
    public float Volume;

    /// <summary>Not named yet. Seen: returned by 16EE540; set to 0.</summary>
    [FieldOffset(0x114)]
    public byte Unk_114;

    [FieldOffset(0x138)]
    public CSEzUpdateTask_CSEzRabbitTask_CSMovieIns EzUpdateTask_CSEzRabbitTask_CSMovieIns;

    /// <summary>Whether a movie was started</summary>
    [FieldOffset(0x168)]
    [Source("16F2F90 refuses to start when it is set, else sets it")]
    public bool IsPlayRequested;

    /// <summary>Whether the movie should end</summary>
    [FieldOffset(0x169)]
    [Source("16F3120 sets it when a movie was started")]
    public bool IsStopRequested;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x178)]
    public uint Unk_178;
}
