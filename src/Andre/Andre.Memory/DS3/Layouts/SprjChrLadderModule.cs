using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrLadderModule</summary>
[GameClass("NS_SPRJ::SprjChrLadderModule", Vtable = 0x289A530, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjChrLadderModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("state machine 302 はしごイベント終了か")]
    public uint LadderEventState;
}
