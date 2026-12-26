using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldBlockTalk. Talk scripts of one map block</summary>
[GameClass("NS_SPRJ::SprjWorldBlockTalk", Vtable = 0x2BD4480, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct SprjWorldBlockTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 11CE7A0 stores its argument; 11CFBF0 prints the map ID and block index from it")]
    public nint BlockInfo;

    /// <summary>The area this map block belongs to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 11CE7A0 stores the area that makes the block; 11D07E0 waits until its LoadState is 2")]
    public SprjWorldAreaTalk* Area;

    /// <summary>0 to be loaded, 1 waiting for the script file, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x18)]
    [Source("constructor 11CE7A0 starts it at 5; the update 11D07E0 and the request 11D0440 move it on")]
    public int LoadState;

    /// <summary>Not named yet. Seen: address passed as rcx to 25ECEA0; address passed as rcx to 25ED270; address passed as rcx to 25ED280.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Array of pointers to the talk scripts that run in the block</summary>
    [FieldOffset(0x80)]
    [Source("11CFCB0 makes one object of 118h bytes for each speaker with a talk ID; 11CF9E0 frees them")]
    public nint TalkAis;

    /// <summary>Number of entries in TalkAis</summary>
    [FieldOffset(0x88)]
    [Source("11CF9E0 frees that many; 11CF180 checks an index with it")]
    public int TalkAiCount;

    /// <summary>True once the talk scripts of the block were made</summary>
    [FieldOffset(0x8C)]
    [Source("11D0710 sets it after 11CFCB0 made the talk scripts; the unload 11CF9E0 clears it")]
    public bool IsReady;

    /// <summary>The file with the talk scripts of the block</summary>
    [FieldOffset(0x90)]
    [Source("11CF730 loads talkscript:/%s.talkesdbnd; debug name m_pTalkesdbndFileCap")]
    public nint ScriptFile;

    /// <summary>Array of the talk events of the block, with the index of each speaker in TalkAis</summary>
    [FieldOffset(0x98)]
    [Source("11CFCB0 makes 28h bytes for each MSB event of kind 23 and writes the speaker numbers in them (11BAB80); 11CF1C0 looks one up")]
    public nint TalkEvents;

    /// <summary>Number of entries in TalkEvents</summary>
    [FieldOffset(0xA0)]
    [Source("11CFCB0 stores the number of MSB events of kind 23")]
    public int TalkEventCount;

    /// <summary>Frames the load has waited for the area</summary>
    [FieldOffset(0xA4)]
    [Source("11D07E0 counts it up while the area is not in use and gives the load up at 255")]
    public int WaitFrames;

    /// <summary>File with the names of the script states, for development; null in the released game</summary>
    [FieldOffset(0xA8)]
    [Source("11CF730 loads TestData:/edd/%s.eddbnd, only when a debug check allows it")]
    public nint DebugNameFile;
}
