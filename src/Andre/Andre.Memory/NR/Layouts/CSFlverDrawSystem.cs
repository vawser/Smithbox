using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFlverDrawSystem</summary>
[GameClass("CS::CSFlverDrawSystem", Vtable = 0x2C90F78, Size = 0x10B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10B0)]
public unsafe struct CSFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    /// <summary>First of two files held for the draw system, released with it.</summary>
    [FieldOffset(0x1080)]
    [Source("function C965A0 gives it back to CSFile and clears it")]
    public nint LoadedFile0;

    [FieldOffset(0x1088)]
    [Source("function C965A0 gives it back to CSFile and clears it")]
    public nint LoadedFile1;

    /// <summary>First of three entries of the texture repository held for drawing models.</summary>
    [FieldOffset(0x1090)]
    [Source("functions C965A0 and C96C30 give it back to the texture repository; C96C30 then stores the new one")]
    public nint Texture0;

    [FieldOffset(0x1098)]
    [Source("as Texture0, in functions C965A0 and C96C30")]
    public nint Texture1;

    [FieldOffset(0x10A0)]
    [Source("as Texture0, in functions C965A0 and C96C30")]
    public nint Texture2;
}
