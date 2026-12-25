using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ScaleformTexRepositoryImp. Its size isn't known: the struct ends at the last field found. Menu textures and images by name, shared by all Scaleform menus</summary>
[GameClass("CS::ScaleformTexRepositoryImp", Vtable = 0x2CB2C78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Scaleform texture manager that makes the textures</summary>
    [FieldOffset(0x78)]
    [Source("set by the Scaleform loader (EC4544); EB3800 makes textures through it")]
    public nint TextureManager;

    /// <summary>Menu textures by name, a tree</summary>
    [FieldOffset(0x88)]
    [Source("inferred: tree head; EB3800, called when textures are reloaded (EC3B50), makes each texture again through TextureManager and takes the entry out")]
    public nint Textures;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 6B0C2BA.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Menu images by name, such as item icons, a tree</summary>
    [FieldOffset(0xB8)]
    [Source("tree head searched by name for icon images (EB2820, called by 794E30)")]
    public nint Images;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to EB22D4.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;
}
