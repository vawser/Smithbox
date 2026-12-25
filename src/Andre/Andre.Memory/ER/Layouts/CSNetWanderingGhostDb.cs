using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetWanderingGhostDb. Ghosts of other players that walk by</summary>
[GameClass("CS::CSNetWanderingGhostDb", Vtable = 0x29D2278, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSNetWanderingGhostDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1DF4E0 inserts into")]
    public nint GhostsAllocator;

    /// <summary>List of the ghosts known here (CSNetWanderingGhostDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("GhostDownloadJob adds to it through 1DE200")]
    public nint GhostsHead;

    [FieldOffset(0x18)]
    [Source("1DF4E0 raises it")]
    public long GhostCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1DFBC0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 1E15A0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Upload of the player's own ghost, or null.</summary>
    [FieldOffset(0x50)]
    [Source("1DF860 makes a ghost of the player and stores its upload here unless one runs, 1CBEE0 cancels it")]
    public nint UploadJob;

    /// <summary>Not named yet. Seen: set to 8.</summary>
    [FieldOffset(0x64)]
    public ulong Unk_64;

    /// <summary>Test switch: all downloaded ghosts get the same byte.</summary>
    [FieldOffset(0x6D)]
    [Source("1DE200 puts GhostTypeOverride in a downloaded ghost while it is set; nothing sets it")]
    public bool IsGhostTypeOverridden;

    /// <summary>Kind of ghost given to downloaded ghosts while the switch before it is set.</summary>
    [FieldOffset(0x6E)]
    [Source("inferred: 1DE200 writes it to byte 1C of the ghost data, constructor 1DDDF0 sets 40")]
    public byte GhostTypeOverride;
}
