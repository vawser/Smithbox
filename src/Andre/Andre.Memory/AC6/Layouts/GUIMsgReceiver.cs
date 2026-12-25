using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GuiFramework::GUIMsgReceiver</summary>
[GameClass("GuiFramework::GUIMsgReceiver", Vtable = 0x3FEF370, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GUIMsgReceiver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
