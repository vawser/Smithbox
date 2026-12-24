using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EneDatManImp. Loaded character models and their data, up to 64 at once</summary>
[GameClass("CS::EneDatManImp", Vtable = 0x2A48D58, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 64 pointers to loaded character data; 0 for an empty place</summary>
    [FieldOffset(0x30)]
    [Source("function 4CE5C0 puts a new CS::EneDat in the first empty place")]
    public nint LoadedChrs;

    /// <summary>Number of users that keep c0000 loaded</summary>
    [FieldOffset(0x230)]
    [Source("functions 4CE6E0 and 4CE7A0 add and take off one user")]
    public int CommonChrUserCount;

    /// <summary>Loaded data of c0000, the human character</summary>
    [FieldOffset(0x238)]
    [Source("function 4CEB70 loads c0000 into it while CommonChrUserCount is above 0")]
    public nint CommonChr;

    [FieldOffset(0x240)]
    public uint Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public byte Unk_260;
}
