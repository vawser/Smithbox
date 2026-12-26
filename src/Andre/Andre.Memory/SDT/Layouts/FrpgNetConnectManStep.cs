using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetConnectManStep</summary>
[GameClass("NS_SPRJ::FrpgNetConnectManStep", Vtable = 0x29B1B90, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct FrpgNetConnectManStep
{
    [FieldOffset(0x0)]
    public SprjStepTask_FrpgNetConnectManStep Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 771320.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: set to the result of 773770; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
