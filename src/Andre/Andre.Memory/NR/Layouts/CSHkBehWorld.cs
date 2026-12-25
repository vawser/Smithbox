using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehWorld", Vtable = 0x2C9B090)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSHkBehWorld
{
    [FieldOffset(0x0)]
    public hkbWorld Base;

    /// <summary>
    /// Tables that link event and variable names of characters to IDs<br/>
    /// Points to a hkbSymbolLinkerContainer<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("D597D0 releases it before the world; D59010 creates it")]
    public nint SymbolLinkerContainer;

    /// <summary>Loads the behavior scripts</summary>
    [FieldOffset(0xC0)]
    [Source("D59010 creates it (D5BEC0); D597D0 releases it")]
    public CSHkBehScriptAssetLoader* ScriptAssetLoader;

    /// <summary>Allocator of the string with the folder of the behavior scripts</summary>
    [FieldOffset(0xC8)]
    [Source("inferred: D59010 sets up the string with the folder action/script; D597D0 frees its buffer")]
    public nint ScriptFolderAllocator;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: compared with 10h; set to Fh.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint DLNonCopyable;
}
