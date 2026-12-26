using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4DbgSoundIdViewer. Debug view that writes the ID of each playing sound at its place in the world</summary>
[GameClass("NS_SPRJ::SprjFD4DbgSoundIdViewer", Vtable = 0x2BA8418, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjFD4DbgSoundIdViewer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Data of the sounds that play</summary>
    [FieldOffset(0x8)]
    [Source("constructor 11176E0 stores its argument")]
    public SprjFD4MoDebugInfo* DebugInfo;

    /// <summary>Width of the text</summary>
    [FieldOffset(0x10)]
    [Source("1118140 scales the text with it; 0.5 at the start")]
    public float IdScaleX;

    /// <summary>Height of the text</summary>
    [FieldOffset(0x14)]
    [Source("1118140 scales the text with it; 0.5 at the start")]
    public float IdScaleY;

    /// <summary>Whether the view is on</summary>
    [FieldOffset(0x18)]
    [Source("menu Debug in 1119550; 1118140 draws nothing while it is 0")]
    public bool IsEnabled;

    /// <summary>Whether the sound IDs are drawn</summary>
    [FieldOffset(0x19)]
    [Source("menu switch in 1119550, read by 1118140")]
    public bool ShowIds;

    /// <summary>Whether more data is drawn beside the ID</summary>
    [FieldOffset(0x1A)]
    [Source("menu switch in 1119550, read by 1118140")]
    public bool ShowDetails;

    /// <summary>Whether the played sounds are counted</summary>
    [FieldOffset(0x1B)]
    [Source("menu switch in 1119550; 1118140 then adds each sound to the statistics")]
    public bool CollectStatistics;

    /// <summary>Whether the statistics are to be emptied</summary>
    [FieldOffset(0x1C)]
    [Source("set from the menu; 1118140 empties the statistics and clears it")]
    public bool IsClearRequested;

    /// <summary>Allocator of the list at StatisticsHead</summary>
    [FieldOffset(0x20)]
    [Source("111AAB0 adds a node with it")]
    public nint StatisticsAllocator;

    /// <summary>Head node of the list of counted sounds</summary>
    [FieldOffset(0x28)]
    [Source("111AAB0 adds an entry for each sound seen the first time")]
    public nint StatisticsHead;

    /// <summary>Number of counted sounds</summary>
    [FieldOffset(0x30)]
    [Source("count of the list at +20")]
    public long StatisticsCount;

    /// <summary>Allocator of the map at StatisticsMapHead</summary>
    [FieldOffset(0x38)]
    [Source("std::map from sound type and ID to the entry")]
    public nint StatisticsMapAllocator;

    /// <summary>Head node of the map that finds the entry of a sound</summary>
    [FieldOffset(0x40)]
    [Source("std::map head of +38")]
    public nint StatisticsMapHead;

    /// <summary>Number of sounds in that map</summary>
    [FieldOffset(0x48)]
    [Source("std::map count of +38")]
    public long StatisticsMapCount;

    [FieldOffset(0x50)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: set to the result of 1119AF0; compared with NS_SPRJ::SprjFD4DbgSoundIdViewer+88; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with a calculation with NS_SPRJ::SprjFD4DbgSoundIdViewer+80; compared with NS_SPRJ::SprjFD4DbgSoundIdViewer+80; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjFD4DbgSoundIdViewer+88; sub NS_SPRJ::SprjFD4DbgSoundIdViewer+88; sub NS_SPRJ::SprjFD4DbgSoundIdViewer+80.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Menu of this view</summary>
    [FieldOffset(0x98)]
    [Source("1119550 creates the menu ID")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
