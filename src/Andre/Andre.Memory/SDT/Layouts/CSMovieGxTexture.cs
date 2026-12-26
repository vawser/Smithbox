using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMovieGxTexture. Texture that shows the picture of a movie, and another texture until there is one</summary>
[GameClass("NS_SPRJ::CSMovieGxTexture", Vtable = 0x2BBC4D8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>The texture shown while there is no movie picture</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1160CE0 stores its argument; the virtuals pass the call on to it while MovieView is null; 1160D70 gives the reference back")]
    public nint WrappedTexture;

    /// <summary>The view of the movie picture; null for none</summary>
    [FieldOffset(0x18)]
    [Source("virtual 10 (1160F10) returns it when it is not null, and all other virtuals then answer for the movie")]
    public nint MovieView;

    /// <summary>Width of the movie picture in pixels</summary>
    [FieldOffset(0x38)]
    [Source("virtual 40 (1160F70) halves it for each mip level")]
    public int Width;

    /// <summary>Height of the movie picture in pixels</summary>
    [FieldOffset(0x3C)]
    [Source("virtual 48 (1160EC0) halves it for each mip level")]
    public int Height;

    /// <summary>Not named yet. Seen: returned by 1160EF0 virtual NS_SPRJ::CSMovieGxTexture[38]; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: returned by 1160E90 virtual NS_SPRJ::CSMovieGxTexture[30]; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;
}
