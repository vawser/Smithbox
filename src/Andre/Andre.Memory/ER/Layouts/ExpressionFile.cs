using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSfxImp points to at 0x118. It has no vtable, so the game doesn't tell its name. Expression from an expression file (expb) that a resolver feeds with values</summary>
[GameClass("CS::CSSfxImp+118")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct ExpressionFile
{
    /// <summary>Which of the two lists of the expression repository holds the file</summary>
    [FieldOffset(0x0)]
    [Source("611030 picks the list of the expression repository with it, 0 or 1")]
    public byte RepositoryIndex;

    /// <summary>ID of the expression</summary>
    [FieldOffset(0x4)]
    [Source("611140 stores it and looks the expression up with it")]
    public int ExpressionId;

    /// <summary>Loaded expression, 0 = not found</summary>
    [FieldOffset(0x8)]
    [Source("result of the lookup CE5E50, evaluated by 611270")]
    public nint Expression;

    /// <summary>Version of the repository at the last lookup</summary>
    [FieldOffset(0x10)]
    [Source("611030 looks the expression up again when the repository's number is higher")]
    public ulong LoadedVersion;

    /// <summary>Gives the expression its input values</summary>
    [FieldOffset(0x18)]
    [Source("611270 passes it to the evaluation as DLExtparamResolver")]
    public CSExtparamResolver* Resolver;

    /// <summary>Record of how long the evaluation takes, 0 = not measured</summary>
    [FieldOffset(0x20)]
    [Source("611270 stores the start time in it, adds the time taken and counts the runs, when it is set")]
    public nint Timing;
}
