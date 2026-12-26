using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLU::DLLuaThread&lt;DLLU::DLLuaVersionTag50&gt;. One Lua thread or the main state, as the scripts use it</summary>
[GameClass("DLLU::DLLuaThread<DLLU::DLLuaVersionTag50>", Vtable = 0x2E08180, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLLuaThread_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The state this thread belongs to</summary>
    [FieldOffset(0x8)]
    [Source("1B8A2E0 passes it on to run a script; 1B89620 reads the state from it")]
    public DLLuaDetail_DLLuaVersionTag50* Detail;

    /// <summary>The Lua state of this thread</summary>
    [FieldOffset(0x10)]
    [Source("1B8CF00 passes it to every Lua call")]
    public nint LuaState;
}
