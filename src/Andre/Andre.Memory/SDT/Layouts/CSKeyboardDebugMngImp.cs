using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSKeyboardDebugMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSKeyboardDebugMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct CSKeyboardDebugMngImp
{
    [FieldOffset(0x8)] public byte Unk_8;
}
