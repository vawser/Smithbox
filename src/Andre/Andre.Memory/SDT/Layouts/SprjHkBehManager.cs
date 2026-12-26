using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehManagerImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehManagerImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SprjHkBehManager
{
    /// <summary>The Havok behavior world of the game</summary>
    [FieldOffset(0x8)]
    [Source("1016040 creates it")]
    public BehaviorWorld* BehaviorWorld;

    /// <summary>Threads and queue the behavior step runs on, owned by the Havok manager</summary>
    [FieldOffset(0x10)]
    [Source("1042480 hands over TaskScheduler and the members after it of FrpgHavokManImp; 1015FA0 switches the threads with it")]
    public nint TaskThreads;

    /// <summary>
    /// Memory for the data of one step<br/>
    /// Points to a hkFixedBlockStreamAllocator<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("1042480 hands over the one of FrpgHavokManImp")]
    public nint BlockStreamAllocator;

    /// <summary>Gets told about events of the behavior world</summary>
    [FieldOffset(0x20)]
    [Source("constructor 10141D0 creates it; 1016040 adds it to the listeners of the world")]
    public nint WorldListener;

    /// <summary>Creates the behaviors of characters</summary>
    [FieldOffset(0x28)]
    [Source("constructor 10141D0 and destructor 10149B0")]
    public CSHkBehCharaCreater* CharacterCreator;

    /// <summary>Not named yet. Seen: passed as rcx to 16556D0; passed as rcx to 1655660; copied to another object.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Aligns characters with each other or with a target</summary>
    [FieldOffset(0x38)]
    [Source("constructor 10141D0 creates it; 1016040 adds it to the world")]
    public CSHkBehDockingSceneModifier* DockingSceneModifier;

    /// <summary>Moves the character proxies during the behavior step</summary>
    [FieldOffset(0x40)]
    [Source("constructor 10141D0 creates it; 1016040 adds it to the world")]
    public CSHkBehCharaProxySceneModifier* CharaProxySceneModifier;

    /// <summary>Puts the characters' feet on the ground</summary>
    [FieldOffset(0x48)]
    [Source("constructor 10141D0 creates it; 1016040 adds it to the world")]
    public CSHkBehFootIkSceneModifier* FootIkSceneModifier;

    /// <summary>Puts the characters' hands on their targets</summary>
    [FieldOffset(0x50)]
    [Source("constructor 10141D0 creates it; 1016040 adds it to the world")]
    public CSHkBehHandIkSceneModifier* HandIkSceneModifier;

    /// <summary>Whether behaviors are updated on several threads</summary>
    [FieldOffset(0x58)]
    [Source("setting Behavior.EnableMultiThread; 1015FA0 picks the step function by it")]
    public bool IsMultithreaded;

    /// <summary>Debug: draws the ray casts of the foot IK</summary>
    [FieldOffset(0x59)]
    [Source("debug menu option in 1015740; B49950 checks it")]
    public bool DrawFootIkRaycasts;

    /// <summary>Whether feet are put on the ground</summary>
    [FieldOffset(0x5A)]
    [Source("debug menu option in 1015740; B41CC0 and FFF390 check it")]
    public bool IsFootIkEnabled;

    /// <summary>Start of the map that counts the instances of each behavior name</summary>
    [FieldOffset(0x60)]
    [Source("std::map used by 1015300")]
    public nint InstanceCountsAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x68)]
    [Source("head node of that map")]
    public nint InstanceCountsHead;

    /// <summary>Number of behavior names in the map</summary>
    [FieldOffset(0x70)]
    [Source("count of that map")]
    public long InstanceNameCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLNonCopyable;
}
