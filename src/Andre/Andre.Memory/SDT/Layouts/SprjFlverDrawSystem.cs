using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFlverDrawSystem</summary>
[GameClass("NS_SPRJ::SprjFlverDrawSystem", Vtable = 0x2B528D8, Size = 0xEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB0)]
public unsafe struct SprjFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    /// <summary>First of two files held for the draw system, released with it.</summary>
    [FieldOffset(0xE80)]
    [Source("F3C470 gives it back to SprjFile and clears it")]
    public nint LoadedFile0;

    [FieldOffset(0xE88)]
    [Source("F3C470 gives it back to SprjFile and clears it")]
    public nint LoadedFile1;

    /// <summary>First of three entries of the texture repository held by the draw system.</summary>
    [FieldOffset(0xE90)]
    [Source("F3C470 and F3CC30 give it back to the texture repository; F3CC30 then stores the new one")]
    public nint Texture0;

    [FieldOffset(0xE98)]
    [Source("as Texture0, in F3C470 and F3CC30")]
    public nint Texture1;

    [FieldOffset(0xEA0)]
    [Source("as Texture0, in F3C470 and F3CC30")]
    public nint Texture2;
}
