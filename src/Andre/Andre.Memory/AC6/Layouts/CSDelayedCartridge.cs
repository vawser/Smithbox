using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrShootModule points to at 0xC68. It has no vtable, so the game doesn't tell its name. A cartridge that is thrown out some time after its shot</summary>
[GameClass("CS::CSChrShootModule+C68", Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSDelayedCartridge
{
    /// <summary>Time in seconds until the cartridge appears.</summary>
    [FieldOffset(0x10)]
    [Source("8EFD80 counts it down and throws the cartridge out with 8F0080 at 0")]
    public float DelayTimer;
}
