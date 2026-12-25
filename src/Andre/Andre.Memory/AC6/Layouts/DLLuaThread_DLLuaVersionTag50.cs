using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLU::DLLuaThread&lt;DLLU::DLLuaVersionTag50&gt;. One Lua thread or the main state, as the scripts use it</summary>
[GameClass("DLLU::DLLuaThread<DLLU::DLLuaVersionTag50>", Vtable = 0x407F4D0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLLuaThread_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The state this thread belongs to</summary>
    [FieldOffset(0x8)]
    [Source("2AA48B0 reads the state and the compile function from it at the places DLLuaDetail keeps them")]
    public DLLuaDetail_DLLuaVersionTag50* Detail;

    /// <summary>The Lua state of this thread</summary>
    [FieldOffset(0x10)]
    [Source("2AB0CD0 and 2AA8BA0 pass it to every Lua call")]
    public nint LuaState;
}
