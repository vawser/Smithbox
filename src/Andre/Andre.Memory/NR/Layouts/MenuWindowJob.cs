using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("CS::MenuWindowJob", Vtable = 0x2C3E118, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Window this job shows; null until it is made</summary>
    [FieldOffset(0x130)]
    [Source("8115E0 uses its menu id and does nothing while it is null")]
    public MenuWindow* Window;
}
