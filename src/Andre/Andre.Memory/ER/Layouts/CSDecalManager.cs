using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x6E8. It has no vtable, so the game doesn't tell its name. Creates decals from DecalParam and keeps track of those that are visible.</summary>
[GameClass("CS::StageRend+6E8", Size = 0xB60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB60)]
public unsafe struct CSDecalManager
{
    [FieldOffset(0x0)]
    [Source("first argument of constructor B2B940")]
    public GXWorld* World;

    /// <summary>Renderer's side of the decals.</summary>
    [FieldOffset(0x8)]
    [Source("constructor B2B940 takes it from the world")]
    public GXDecalManager* DecalManager;

    [FieldOffset(0x10)]
    [Source("constructor argument (B2B940)")]
    public CSPersCam* Camera;

    /// <summary>Draw object of the main player's model.</summary>
    [FieldOffset(0x18)]
    [Source("setter CCDDF0 gets it from the main player's model (651EF0 calls 3F4E40), 655840 clears it; B2C810 hands it to new decals")]
    public nint MainPlayerModel;

    [FieldOffset(0x20)]
    [Source("function B2BF00 frees the list after it through it")]
    public nint DecalGroupsAllocator;

    /// <summary>Decals in the world, in groups.</summary>
    [FieldOffset(0x28)]
    [Source("function B264F0 takes entries of 130h bytes from it by index; B2F360 limits their number of decals")]
    public nint DecalGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the same list (B26530 counts its entries)")]
    public nint DecalGroupsEnd;

    [FieldOffset(0x38)]
    [Source("third pointer of the same list, cleared by B2BF00")]
    public nint DecalGroupsCapacityEnd;

    [FieldOffset(0x48)]
    [Source("function B27230 gives a finished entry back through it")]
    public nint AnimatedDecalsAllocator;

    /// <summary>Decals whose glow or opacity still changes.</summary>
    [FieldOffset(0x50)]
    [Source("function B27230 goes through this linked list each frame, adds the frame time and removes entries with nothing left to change")]
    public nint AnimatedDecals;

    [FieldOffset(0x58)]
    [Source("counted down by function B27230 when an entry is removed")]
    public long AnimatedDecalCount;

    [FieldOffset(0x68)]
    [Source("function B2D570 gives a finished entry back through it")]
    public nint PendingDecalsAllocator;

    /// <summary>Decals that wait for their delay to end.</summary>
    [FieldOffset(0x70)]
    [Source("function B2C560 adds an entry here and B2D570 counts its delay down and removes it when it was made")]
    public nint PendingDecals;

    [FieldOffset(0x78)]
    [Source("counted down by function B2D570 when an entry is removed")]
    public long PendingDecalCount;

    [FieldOffset(0xB8)]
    [Source("function B2C810 gives MainPlayerModel to a new decal only when it is set; starts at 1")]
    public bool HandsOverPlayerModel;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC6)]
    public byte Unk_C6;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC7)]
    public byte Unk_C7;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0xC9)]
    public byte Unk_C9;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0x4D8)]
    public ICSPreMapDecalDataEditorImpl ICSPreMapDecalDataEditorImpl;

    /// <summary>Decals made this frame through the model function.</summary>
    [FieldOffset(0xB40)]
    [Source("function B2C810 adds 1 for every decal it makes; B2D570 clears it each frame")]
    public int ModelDecalCount;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+6E8&gt;+B50; set to 0.</summary>
    [FieldOffset(0xB44)]
    public uint Unk_B44;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+6E8&gt;+B54; set to 0.</summary>
    [FieldOffset(0xB48)]
    public uint Unk_B48;

    /// <summary>Same count for the previous frame.</summary>
    [FieldOffset(0xB4C)]
    [Source("function B2D570 copies ModelDecalCount into it before clearing that")]
    public int LastModelDecalCount;
}
