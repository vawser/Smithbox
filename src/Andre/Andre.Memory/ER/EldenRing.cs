namespace Andre.Memory.ER;

/// <summary>The build of Elden Ring that the layouts in this namespace were traced from.</summary>
public static class EldenRing
{
    public static readonly GameExecutable Executable = new("ER", "eldenring.exe", new Version(2, 7, 2, 0), 8);
}
