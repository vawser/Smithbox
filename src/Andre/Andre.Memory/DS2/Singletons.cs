namespace Andre.Memory.DS2;

/// <summary>The objects Dark Souls II has one of, and where their global pointers are.</summary>
public static class Singletons
{
    public static readonly Singleton<GameManager> GameManager = new("GameManagerImp", 0x1150414, new("8B 0D ?? ?? ?? ?? 8B 49 1C 85 C9", 2, 0), 4);
    public static readonly Singleton<MainApp> MainApp = new("MainApp", 0x119A6E4, new("8B 0D ?? ?? ?? ?? 8B 49 2C 0F 57 C0", 2, 0), 4);
}
