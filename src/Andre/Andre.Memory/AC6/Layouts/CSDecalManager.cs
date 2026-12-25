using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::StageRend points to at 0x7C0. It has no vtable, so the game doesn't tell its name. Creates decals from DecalParam and keeps track of those that are visible.</summary>
[GameClass("CS::StageRend+7C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB78)]
public unsafe struct CSDecalManager
{
    [FieldOffset(0x0)]
    [Source("first argument of constructor 12BDDC0")]
    public GXWorld* World;

    /// <summary>Renderer's side of the decals.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 12BDDC0 takes it from the world")]
    public GXDecalManager* DecalManager;

    [FieldOffset(0x10)]
    [Source("constructor argument (12BDDC0)")]
    public CSPersCam* Camera;

    /// <summary>Draw object of the main player's model.</summary>
    [FieldOffset(0x18)]
    [Source("setter 151DEB0 gets it from the main player's model (B639F0); 634E870 hands it to new decals")]
    public nint MainPlayerModel;

    [FieldOffset(0x20)]
    [Source("function 12BE3C0 frees the list after it through it")]
    public nint DecalGroupsAllocator;

    /// <summary>Decals in the world, in groups.</summary>
    [FieldOffset(0x28)]
    [Source("function 12A2904 takes entries of 130h bytes from it by index; 12C24B0 limits their number of decals")]
    public nint DecalGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the same list (12A2950 counts its entries)")]
    public nint DecalGroupsEnd;

    [FieldOffset(0x38)]
    [Source("third pointer of the same list, cleared by 12BE3C0")]
    public nint DecalGroupsCapacityEnd;

    [FieldOffset(0x48)]
    [Source("function 12A3840 gives a finished entry back through it")]
    public nint AnimatedDecalsAllocator;

    /// <summary>Decals whose glow or opacity still changes.</summary>
    [FieldOffset(0x50)]
    [Source("function 12A3840 goes through this linked list each frame, adds the frame time and removes entries with nothing left to change")]
    public nint AnimatedDecals;

    [FieldOffset(0x58)]
    [Source("counted down by function 12A3840 when an entry is removed")]
    public long AnimatedDecalCount;

    [FieldOffset(0x68)]
    [Source("function 12C0180 gives a finished entry back through it")]
    public nint PendingDecalsAllocator;

    /// <summary>Decals that wait for their delay to end.</summary>
    [FieldOffset(0x70)]
    [Source("function 12BEB40 adds an entry here and 12C0180 counts its delay down and removes it when it was made")]
    public nint PendingDecals;

    [FieldOffset(0x78)]
    [Source("counted down by function 12C0180 when an entry is removed")]
    public long PendingDecalCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 12BE4D0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xD8)]
    [Source("function 634E870 gives MainPlayerModel to a new decal only when it is set; starts at 1")]
    public bool HandsOverPlayerModel;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE6)]
    public byte Unk_E6;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE7)]
    public byte Unk_E7;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE8)]
    public byte Unk_E8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE9)]
    public byte Unk_E9;

    [FieldOffset(0x4F8)]
    public ICSPreMapDecalDataEditorImpl ICSPreMapDecalDataEditorImpl;

    /// <summary>Decals made this frame through the model function.</summary>
    [FieldOffset(0xB68)]
    [Source("function 12BEEC0 adds 1 for every decal it makes; 12C0180 clears it each frame")]
    public int ModelDecalCount;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+7C0&gt;+B78; set to 0.</summary>
    [FieldOffset(0xB6C)]
    public uint Unk_B6C;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+7C0&gt;+B7C; inc; set to 0.</summary>
    [FieldOffset(0xB70)]
    public uint Unk_B70;

    /// <summary>Same count for the previous frame.</summary>
    [FieldOffset(0xB74)]
    [Source("function 12C0180 copies ModelDecalCount into it before clearing that")]
    public int LastModelDecalCount;
}
