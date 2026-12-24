using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLAllocatedStr&lt;1,DLTX::DLCodedStr&lt;1&gt; &gt;</summary>
[GameClass("DLTX::DLAllocatedStr<1,DLTX::DLCodedStr<1> >", Vtable = 0x29D2D08, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLAllocatedStr_1_DLCodedStr_1
{
    [FieldOffset(0x0)] public DLCodedStr_1 Base;
    [FieldOffset(0x1E)] public byte Unk_1E;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
