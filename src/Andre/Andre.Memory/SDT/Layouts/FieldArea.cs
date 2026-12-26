using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FieldArea. Holds the loaded maps and updates what is in them</summary>
[GameClass("NS_SPRJ::FieldArea", Vtable = 0x29D9E28, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct FieldArea
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map files being loaded and unloaded.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 80DA00 stores what 82E010 made")]
    public WorldRes* WorldRes;

    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 80DA00 stores its argument, 80EAA0 looks up the block of a collision in it")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of the map block the player is in; keeps the last one while the player is in the air.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 80DA00 stores its argument, the block of the map to load; 8108F0 stores the block of the collision the player stands on in each update, 8122B0 the block of the place the player is moved to; 80EA80 gives it to the loading of map blocks as the block to keep whole")]
    public int BlockIndex;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 115B7F0; tested for 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Decides which map blocks are kept loaded.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 80DA00 makes it")]
    public FieldBackread* Backread;

    /// <summary>Lua file shared by all event scripts.</summary>
    [FieldOffset(0x80)]
    [Source("80E8C0 loads script:/eventCommon.luabnd")]
    public nint EventCommonScript;

    /// <summary>The AI script file all enemies share.</summary>
    [FieldOffset(0x88)]
    [Source("80E8C0 loads aiscript:/aiCommon.luabnd")]
    public nint CommonAiScript;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 817B40.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: set to the result of 8124F0; points to an object: reads its +0 (UInt64); passed as r9 to 817B40.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Debug switch: shows a measure in the world.</summary>
    [FieldOffset(0xC2)]
    [Source("debug menu 80F210; 8129A0 then draws lines from MeasureStart to the player")]
    public bool IsMeasureShown;

    /// <summary>Debug request: starts the measure again at the player.</summary>
    [FieldOffset(0xC3)]
    [Source("debug menu 80F210; 8129A0 then stores the player's position in MeasureStart and clears it")]
    public bool IsMeasureResetRequested;

    /// <summary>Debug: position where the measure starts.</summary>
    [FieldOffset(0xD0)]
    [Source("8129A0 stores the player's position here on a reset and draws the measure from it")]
    public Vector4 MeasureStart;
}
