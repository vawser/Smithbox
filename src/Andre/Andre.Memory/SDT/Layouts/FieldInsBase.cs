using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FieldInsBase. Start of everything that is placed in the map: characters, objects, map collision and bullets</summary>
[GameClass("NS_SPRJ::FieldInsBase", Vtable = 0x29E8238, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FieldInsBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of this object. Bits 28 and up are its type: 0 map collision, 1 character, 2 object, 3 bullet, 4 grass. The bits below hold the number of the map block and the number inside the block.</summary>
    [FieldOffset(0x8)]
    [Source("872B40 stores it; C33200 and C331D0 take it apart with one table row per type (names HIT, CHR, OBJ, BULLET, GRASS)")]
    public uint FieldInsHandle;
}
