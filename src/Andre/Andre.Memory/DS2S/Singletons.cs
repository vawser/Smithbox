namespace Andre.Memory.DS2S;

/// <summary>The objects Dark Souls II: Scholar of the First Sin has one of, and where their global pointers are.</summary>
public static class Singletons
{
    public static readonly Singleton<FeLayoutSceneLinked> FeLayoutSceneLinked = new("FeLayoutSceneLinked", 0x1875530, new("48 8B 05 ?? ?? ?? ?? 48 8B D8 48 85 C0", 3, 7));
    public static readonly Singleton<GameManager> GameManager = new("GameManagerImp", 0x16148F0, new("48 8B 05 ?? ?? ?? ?? 48 8B 48 20 48 85 C9", 3, 7));
    public static readonly Singleton<KatanaMainApp> KatanaMainApp = new("KatanaMainApp", 0x16751F8, new("48 8B 05 ?? ?? ?? ?? 0F 29 74 24 20 48 8B 48 40", 3, 7));
}
