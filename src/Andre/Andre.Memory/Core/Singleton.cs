namespace Andre.Memory;

/// <summary>An object the game has one of, kept in a global pointer.</summary>
public abstract class Singleton(string className, uint rva, Signature? signature)
{
    /// <summary>The class as the game names it</summary>
    public string ClassName { get; } = className;

    /// <summary>Where the global pointer is, relative to the image base, in the build the layouts were traced from</summary>
    public uint Rva { get; } = rva;

    /// <summary>Code that refers to the global pointer, or null when no short unique one was found</summary>
    public Signature? Signature { get; } = signature;

    /// <summary>The object's address, or 0 while the game has none (many exist only once a world is loaded)</summary>
    /// <param name="memory">The game</param>
    /// <param name="code">Pass this for a build the layouts weren't traced from: the global is then found by its signature</param>
    /// <exception cref="InvalidOperationException">The signature doesn't lead to one address in this build</exception>
    public unsafe nint GetAddress(IMemory memory, CodeImage? code = null)
    {
        uint at = code == null ? Rva : (Signature == null ? null : code.Find(Signature)) ?? throw new InvalidOperationException($"{ClassName} could not be found in this build");
        return PointerSize == 8 ? memory.Read((nint*)memory.At(at)) : (nint)memory.Read((uint*)memory.At(at));
    }

    protected abstract int PointerSize { get; }
}

/// <summary>A singleton whose layout is known.</summary>
public sealed unsafe class Singleton<T>(string className, uint rva, Signature? signature, int pointerSize = 8) : Singleton(className, rva, signature) where T : unmanaged
{
    protected override int PointerSize => pointerSize;

    /// <inheritdoc cref="Singleton.GetAddress"/>
    public T* Get(IMemory memory, CodeImage? code = null) => (T*)GetAddress(memory, code);
}

/// <summary>A singleton that is named and located, but whose fields haven't been traced.</summary>
public sealed class OpaqueSingleton(string className, uint rva, Signature? signature, int pointerSize = 8) : Singleton(className, rva, signature)
{
    protected override int PointerSize => pointerSize;
}
