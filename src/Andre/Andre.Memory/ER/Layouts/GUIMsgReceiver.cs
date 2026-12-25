using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GuiFramework::GUIMsgReceiver</summary>
[GameClass("GuiFramework::GUIMsgReceiver", Vtable = 0x3075D78, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GUIMsgReceiver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
