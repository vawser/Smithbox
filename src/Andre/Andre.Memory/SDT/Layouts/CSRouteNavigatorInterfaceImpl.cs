using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRouteManager::CSRouteNavigatorInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjRouteManager::CSRouteNavigatorInterfaceImpl", Vtable = 0x294A230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12)]
public unsafe struct CSRouteNavigatorInterfaceImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("SprjRouteManager constructor 5B9DB0")]
    public CSAiThink* AiThink;

    /// <summary>In the caution state, search paths as in battle.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5B9DB0 reads the game property GameData.UseBattleFindPathWhenCautionState")]
    public bool UsesBattlePathInCaution;

    /// <summary>In the find state, search paths as in battle.</summary>
    [FieldOffset(0x11)]
    [Source("constructor 5B9DB0 reads the game property GameData.UseBattleFindPathWhenFindState")]
    public bool UsesBattlePathInFind;
}
