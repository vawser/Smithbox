using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSessionManagerImp points to at 0x188. It has no vtable, so the game doesn't tell its name. Brings the player back into the area of the shared session</summary>
[GameClass("CS::CSSessionManagerImp+188")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct StayInAreaWarp
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded FD4::FD4StepBase&lt;CS::CSStayInMultiplayAreaWarpStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint FD4StepBase_CSStayInMultiplayAreaWarpStep;
}
