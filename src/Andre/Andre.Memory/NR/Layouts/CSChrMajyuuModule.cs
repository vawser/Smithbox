using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrMajyuuModule. Links the Executor and the beast of the Ultimate Art, which are two characters. Both have this module; each side uses the handle of the other.</summary>
[GameClass("CS::CSChrMajyuuModule", Vtable = 0x2C13008, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrMajyuuModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>On the player: handle of the beast character. Not valid on the beast.</summary>
    [FieldOffset(0x10)]
    [Source("4576A0 moves this character along with the owner; 4583A0 gives it the owner's HP when the change starts")]
    public ulong BeastHandle;

    /// <summary>On the beast: handle of the player who became it. Not valid on the player.</summary>
    [FieldOffset(0x18)]
    [Source("457DC0 returns it only when it is a player; 457790 gives it the SpEffects of the beast")]
    public ulong PlayerHandle;

    /// <summary>On the player: the beast is in play instead of the player.</summary>
    [FieldOffset(0x20)]
    [Source("4583A0 sets it once the beast has taken over and clears it when the player is back")]
    public bool IsTransformed;

    /// <summary>On the player: asks for the change to the beast, -1 for none.</summary>
    [FieldOffset(0x21)]
    [Source("4583A0 changes to the beast unless it is -1, then writes -1")]
    public sbyte TransformRequest;

    /// <summary>On the beast: asks for the change back. The player gets SpEffect 60900 with 0, 60910 with 1, 60920 with 2; -1 for none.</summary>
    [FieldOffset(0x22)]
    [Source("4583A0 changes back unless it is -1, picks the SpEffect by it, then writes -1")]
    public sbyte RevertRequest;

    /// <summary>On the player: the beast still has to be set up for the first time.</summary>
    [FieldOffset(0x24)]
    [Source("constructor sets it; 458960 prepares the beast once and clears it")]
    public bool NeedsBeastSetup;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>On the beast: head of a list of SpEffect changes the player gets too.</summary>
    [FieldOffset(0x48)]
    [Source("4582B0 adds the SpEffects of the beast's TAE events, 457790 gives them to the player and empties the list")]
    public nint SharedSpEffectList;

    [FieldOffset(0x50)]
    [Source("element count of the list at SharedSpEffectList")]
    public ulong SharedSpEffectCount;

    [FieldOffset(0x59)]
    public byte Unk_59;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
