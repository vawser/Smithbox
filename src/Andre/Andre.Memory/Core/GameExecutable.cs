namespace Andre.Memory;

/// <summary>The build of a game that a set of layouts was traced from.</summary>
/// <param name="Name">The game's short name, which is also the last part of its namespace</param>
/// <param name="FileName">The executable's file name</param>
/// <param name="Version">The file version of the executable. Other versions may differ in any address or offset.</param>
/// <param name="PointerSize">8, or 4 for the 32-bit games</param>
public sealed record GameExecutable(string Name, string FileName, Version Version, int PointerSize);
