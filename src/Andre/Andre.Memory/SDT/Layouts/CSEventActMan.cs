using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventActManImp. Prompts that talk scripts ask for.</summary>
[GameClass("NS_SPRJ::SprjEventActManImp", Vtable = 0x298E600, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSEventActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Only shown in the debug menu.</summary>
    [FieldOffset(0x28)]
    [Source("debug text IsPadEnabled 【TRUE】 (6A8960); the constructor of SprjLuaEventObserver 67DAD0 sets it")]
    public bool IsPadEnabled;

    [FieldOffset(0x30)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Talk that asked for the first prompt, -1 for none.</summary>
    [FieldOffset(0x40)]
    [Source("11C92D0 stores it for the talk script, A775B0 hands it to SprjWorldTalkManImpl.UsedPromptTalkId")]
    public int FirstTalkId;

    /// <summary>ActionButtonParam row of the first prompt.</summary>
    [FieldOffset(0x44)]
    [Source("11C92D0 stores it, A775B0 offers the prompt")]
    public int FirstActionButtonParamId;

    /// <summary>The first entry is filled.</summary>
    [FieldOffset(0x48)]
    [Source("A775B0 skips the entry without it")]
    public bool HasFirst;

    /// <summary>Talk that asked for the second prompt, -1 for none.</summary>
    [FieldOffset(0x4C)]
    [Source("11C92D0, A775B0")]
    public int SecondTalkId;

    /// <summary>ActionButtonParam row of the second prompt.</summary>
    [FieldOffset(0x50)]
    [Source("11C92D0, A775B0")]
    public int SecondActionButtonParamId;

    /// <summary>The second entry is filled.</summary>
    [FieldOffset(0x54)]
    [Source("A775B0 skips the entry without it")]
    public bool HasSecond;
}
