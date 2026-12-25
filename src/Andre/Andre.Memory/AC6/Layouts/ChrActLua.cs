using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldChrManImp points to at 0xA5D0. It has no vtable, so the game doesn't tell its name. Lua state of the characters' behaviour scripts, built like CSAiLua</summary>
[GameClass("CS::WorldChrManImp+A5D0", Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct ChrActLua
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50; passed as rcx to 12B439E.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with argument r9; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: inc.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The Lua state itself</summary>
    [FieldOffset(0xB8)]
    [Source("95F0D0 gives it to the Lua console server under the name \"CHR_BEHAVIOR\"; 95F290 looks functions up in it")]
    public nint LuaState;
}
