namespace Andre.Memory;

/// <summary>Ties a layout to the class it describes in the game's executable.</summary>
/// <param name="name">The class as the game names it, with its namespaces</param>
[AttributeUsage(AttributeTargets.Struct)]
public sealed class GameClassAttribute(string name) : Attribute
{
    public string Name { get; } = name;

    /// <summary>Where the class's vtable is in the executable, relative to the image base; 0 for a class without one</summary>
    public uint Vtable { get; init; }

    /// <summary>The size the game allocates for the class; 0 when no allocation of it was found, so the layout may go on past the end of the struct</summary>
    public int Size { get; init; }
}

/// <summary>Where the name or meaning of a field comes from, for fields that are more than an observed offset and type.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class SourceAttribute(string evidence) : Attribute
{
    public string Evidence { get; } = evidence;
}
