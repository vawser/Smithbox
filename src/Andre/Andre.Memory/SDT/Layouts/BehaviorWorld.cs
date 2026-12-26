using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjHkBehManagerImplement points to at 0x8. It has no vtable, so the game doesn't tell its name. The Havok behavior world of the game and what its characters share</summary>
[GameClass("NS_SPRJ::SprjHkBehManagerImplement+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct BehaviorWorld
{
    /// <summary>Havok's behavior world</summary>
    [FieldOffset(0x0)]
    [Source("constructor 1017010 stores it")]
    public hkbWorld* World;

    /// <summary>
    /// Context for Havok's behavior debugger. Always null in this game.<br/>
    /// Points to a hkbBehaviorContext<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("1017AA0 creates it only when it is given a visual debugger; 1199740 gives it the one of FrpgHavokManImp, which this game never creates")]
    public nint BehaviorContext;

    /// <summary>Tables that link event and variable names of characters to IDs</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1017010 creates it")]
    public nint SymbolLinkerContainer;

    /// <summary>Loads the behavior scripts</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1017010 creates it")]
    public SprjHkBehScriptAssetLoader* ScriptAssetLoader;

    /// <summary>Folder the behavior scripts are in</summary>
    [FieldOffset(0xA8)]
    [Source("constructor 1017010 sets it to \"action/script/\", or to \"script_interroot/action/\" with the setting Havok.Behavior.IsUseScriptDebug; 1017A80 returns it to 10100C0, which makes the script's path with it")]
    public nint ScriptFolder;

    /// <summary>Not named yet. Seen: compared with 10h.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLNonCopyable;
}
