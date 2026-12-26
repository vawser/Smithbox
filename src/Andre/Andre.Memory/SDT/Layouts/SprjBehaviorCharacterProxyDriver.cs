using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBehaviorCharacterProxyDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjBehaviorCharacterProxyDriver", Vtable = 0x2B809B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct SprjBehaviorCharacterProxyDriver
{
    [FieldOffset(0x0)]
    public hkbCharacterControllerDriver Base;

    /// <summary>Character that is moved</summary>
    [FieldOffset(0xB0)]
    [Source("1044050 moves the character through the module at 50 of it and looks up its foot targets through the modules at 1FF8")]
    public ChrIns* Owner;
}
