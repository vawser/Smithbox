using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehScriptAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehScriptAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjHkBehScriptAdapterImplement
{
    /// <summary>Answers the behavior scripts' env function when asked by name</summary>
    [FieldOffset(0x0)]
    [Source("1042480 sets it to B4E560; 1010A60 calls it when a name was given")]
    public nint EnvByNameCallback;

    /// <summary>Carries out the behavior scripts' act function when asked by name</summary>
    [FieldOffset(0x8)]
    [Source("1042480 sets it to B4E4E0; 1010790 calls it when a name was given")]
    public nint ActByNameCallback;

    /// <summary>Answers the behavior scripts' env function when asked by number</summary>
    [FieldOffset(0x10)]
    [Source("1042480 sets it to B4E590; 1010A60 calls it when a number was given")]
    public nint EnvCallback;

    /// <summary>Carries out the behavior scripts' act function when asked by number</summary>
    [FieldOffset(0x18)]
    [Source("1042480 sets it to B4E520; 1010790 calls it when a number was given")]
    public nint ActCallback;
}
