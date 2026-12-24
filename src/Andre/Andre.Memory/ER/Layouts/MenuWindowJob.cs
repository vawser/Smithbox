using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("CS::MenuWindowJob", Vtable = 0x2AAE958, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public CSScaleformValue ScaleformValue;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public Vector4 Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Window this job shows; null until it is made</summary>
    [FieldOffset(0x130)]
    [Source("made and shown by the job (7AE4F0), which then sets the menu flag and plays the opening sound of its table row")]
    public MenuWindow* Window;
}
