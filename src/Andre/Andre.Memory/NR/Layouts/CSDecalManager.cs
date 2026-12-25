using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x720. It has no vtable, so the game doesn't tell its name. Creates decals from DecalParam and keeps track of those that are visible.</summary>
[GameClass("CS::StageRend+720", Size = 0xB60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB60)]
public unsafe struct CSDecalManager
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Renderer's side of the decals.</summary>
    [FieldOffset(0x8)]
    [Source("constructor C65D00 takes it from the world")]
    public GXDecalManager* DecalManager;

    [FieldOffset(0x10)]
    [Source("constructor argument (C65D00)")]
    public CSPersCam* Camera;

    /// <summary>Draw object of the main player's model.</summary>
    [FieldOffset(0x18)]
    [Source("setter E16390 gets it from the main player's model (667650 calls 3D4C80)")]
    public nint MainPlayerModel;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C612C0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Decals in the world, in groups.</summary>
    [FieldOffset(0x28)]
    [Source("function C612C0 takes entries from it by index")]
    public nint DecalGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the same list (C60370)")]
    public nint DecalGroupsEnd;

    [FieldOffset(0x38)]
    [Source("third pointer of the same list, cleared by C663A0")]
    public nint DecalGroupsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C6AB80.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Decals that wait for their delay to end.</summary>
    [FieldOffset(0x70)]
    [Source("function C67970 goes through this linked list each frame and removes finished entries")]
    public nint PendingDecals;

    [FieldOffset(0x78)]
    [Source("counted up by function C668D0 when an entry is added")]
    public long PendingDecalCount;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC6)]
    public byte Unk_C6;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC7)]
    public byte Unk_C7;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC8)]
    public byte Unk_C8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC9)]
    public byte Unk_C9;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0x4D8)]
    public ICSPreMapDecalDataEditorImpl ICSPreMapDecalDataEditorImpl;

    /// <summary>Decals made this frame through the model function.</summary>
    [FieldOffset(0xB40)]
    [Source("function C67970 copies it into LastModelDecalCount each frame and clears it")]
    public int ModelDecalCount;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+720&gt;+B50; set to 0.</summary>
    [FieldOffset(0xB44)]
    public uint Unk_B44;

    /// <summary>Not named yet. Seen: copied to CSDecalManager&lt;CS::StageRend+720&gt;+B54; set to 0.</summary>
    [FieldOffset(0xB48)]
    public uint Unk_B48;

    /// <summary>Same count for the previous frame.</summary>
    [FieldOffset(0xB4C)]
    [Source("function C67970 copies ModelDecalCount into it")]
    public int LastModelDecalCount;
}
