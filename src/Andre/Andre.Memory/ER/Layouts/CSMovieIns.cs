using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieIns</summary>
[GameClass("CS::CSMovieIns", Vtable = 0x2BE4CB8, Size = 0x5E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E8)]
public unsafe struct CSMovieIns
{
    [FieldOffset(0x0)] public CSStepLocal_CSMovieIns Base;

    /// <summary>Points to a CS::CSMovieGxTexture</summary>
    [FieldOffset(0xA8)] public nint MovieGxTexture;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xE0)] public ulong Unk_E0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieIns&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)] public nint EzUpdateTask_CSEzRabbitTask_CSMovieIns;
    [FieldOffset(0x120)] public CSMovieIns* Unk_120;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x5D8)] public ulong Unk_5D8;
}
