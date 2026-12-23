#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// State machines (ESD: talk scripts, and AI, menus and characters in the older games) as the games read them. Elden Ring:
/// 142627860 (header), 142627D50 and 142628510 (turn offsets into pointers), 142089170 (starts a machine), 14208B8C0 (conditions),
/// 14208C690 and 14208C4C0 (commands), 14206E590 with the table at 143C4C760 (expressions).
/// Whether the game knows a command or function is not checked.
/// Evidence: Claude/Documentation/File Read Rules (ER)/9. State Machines (ESD).md
/// </summary>
public sealed class EsdGameReader : IGameFileReader
{
    private const int StackSize = 64;                 // ER 14208A4E0
    private static readonly string[] Names = ["machines", "states", "conditions", "commands", "arguments"];

    public bool Handles(string name, GameFile f) => name.EndsWith(".esd", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.EsdVersion is { } version)
            new Reading(f, r, version, r.Game.EsdIsWide).Run();
    }

    private sealed class Reading(GameFile f, GameReadReport r, int version, bool wide)
    {
        private readonly int size = wide ? 8 : 4;
        private readonly long[] starts = new long[5];
        private readonly int[] counts = new int[5];
        private int[] sizes = [];
        private long start, end, pointers;
        private int pointerCount;
        private readonly HashSet<long> doneConditions = [], openConditions = [];
        private readonly HashSet<int> machines = [];
        private readonly List<(long At, int Id, string Where)> calls = [];

        private long V(long at) => wide ? f.I64(at) : f.I32(at);
        private bool Inside(long at, long length) => at >= 0 && length >= 0 && at <= end - start && length <= end - start - at;

        public void Run()
        {
            if (!f.Has(0, 0x6C) || f.U32(0) != (wide ? 0x4C537366u : 0x4C535366u) || f.U32(4) > 1)       // "fsSL", "fSSL"
            {
                r.Fatal("ESD-Format", 0, "This is not a state machine file of this game. The game would refuse it.");
                return;
            }

            if (f.I32(8) != version || f.I32(0xC) != version)
            {
                r.Fatal("ESD-Version", 8, $"The file has format version {f.I32(8)}, but {r.Game.Name} only takes {version}. The game would refuse it.");
                return;
            }

            start = 0x18 + f.U32(0x10);
            end = start + f.U32(0x14);
            sizes = wide ? [0x20, 0x48, 0x38, 0x18, 0x10] : [0x10, 0x24, 0x1C, 0x10, 8];

            if (f.I32(0x10) != 0x54 || f.I32(0x18) != 6 || end > f.Length)
            {
                r.Fatal("ESD-Data", 0x10, "The file is cut short, or its header is damaged. The game would refuse it, or crash.");
                return;
            }

            // The parts follow each other: the game doesn't use their offsets
            var at = start + f.U32(0x1C) * (long)f.U32(0x20);

            for (var i = 0; i < 5; i++)
            {
                (starts[i], counts[i]) = (at, f.I32(0x28 + i * 8));

                if (f.I32(0x24 + i * 8) != sizes[i] || counts[i] < 0 || at + (long)counts[i] * sizes[i] > end)
                {
                    r.Fatal("ESD-Data", 0x24 + i * 8, $"The list of {Names[i]} doesn't fit in the file. The game doesn't check this and will likely crash.");
                    return;
                }

                at += (long)counts[i] * sizes[i];
            }

            (pointers, pointerCount) = (at, f.I32(0x50));

            if (pointerCount < 0 || at + (long)pointerCount * size > end || pointerCount > 0 && start + f.U32(0x4C) != at)
            {
                r.Fatal("ESD-Data", 0x4C, "The list of condition links is not where the game expects it. The game doesn't check this and will likely crash.");
                return;
            }

            for (var i = 0; i < counts[0]; i++)
                Machine(starts[0] + i * sizes[0]);

            // The game looks in the file, then in the others it has loaded, and uses the result without a check (ER 142089E70)
            foreach (var (from, id, where) in calls)
                if (!machines.Contains(id))
                    r.Wrong("ESD-MissingMachine", from, $"{where} calls the machine {MachineName(id)}, which is not in this file. The game will likely crash there, unless another file it has loaded has that machine.");
        }

        private static string MachineName(int id) => id < 0 ? $"x{id - int.MinValue}" : id.ToString();
        private string StateName(long state, string machine) => $"State {V(state)} of the machine {machine}";

        /// <summary>
        /// Only records in the lists get their offsets turned into pointers, so any other place is a crash
        /// </summary>
        private bool Records(int list, long offset, long count, long from, string what)
        {
            if (count == 0)
                return false;

            var at = start + offset - starts[list];

            if (count > 0 && at >= 0 && at % sizes[list] == 0 && at / sizes[list] < counts[list] && count <= counts[list] - at / sizes[list])
                return true;

            r.Fatal("ESD-Data", from, $"{what} has {Names[list]} outside their list in the file. The game doesn't check this and will likely crash.");
            return false;
        }

        private void Machine(long at)
        {
            var id = (int)V(at);
            var name = MachineName(id);

            if (!machines.Add(id))
                r.Wrong("ESD-SharedMachine", at, $"The file has the machine {name} twice. The game only uses the first.");

            var (states, count, initial) = (V(at + size), V(at + size * 2), V(at + size * 3));

            if (count <= 0 || initial < 0)
            {
                r.Fatal("ESD-NoState", at, $"The machine {name} has no state to start in. The game will crash when it starts.");
                return;
            }

            if (!Records(1, states, count, at, $"The machine {name}") || !Records(1, initial, 1, at, $"The machine {name}"))
                return;

            for (var i = 0L; i < count; i++)
                State(start + states + i * sizes[1], name);

            State(start + initial, name);
        }

        private readonly HashSet<long> doneStates = [];

        private void State(long at, string machine)
        {
            if (!doneStates.Add(at))
                return;

            var name = StateName(at, machine);
            Conditions(V(at + size), V(at + size * 2), at, name);

            for (var i = 0; i < 3; i++)
                Commands(V(at + size * (3 + i * 2)), V(at + size * (4 + i * 2)), at, name);
        }

        private void Conditions(long links, long count, long from, string name)
        {
            if (count == 0)
                return;

            var first = start + links - pointers;

            if (count < 0 || first < 0 || first % size != 0 || first / size + count > pointerCount)
            {
                r.Fatal("ESD-Data", from, $"{name} has conditions outside their list in the file. The game doesn't check this and will likely crash.");
                return;
            }

            for (var i = 0L; i < count; i++)
                Condition(V(start + links + i * size), start + links + i * size, name);
        }

        private void Condition(long offset, long from, string name)
        {
            if (!Records(2, offset, 1, from, name))
                return;

            var at = start + offset;

            if (openConditions.Contains(at))
            {
                r.Fatal("ESD-Loop", at, $"{name} has a condition that is inside itself. The game would check it without end, and crash.");
                return;
            }

            if (!doneConditions.Add(at))
                return;

            openConditions.Add(at);

            if (V(at) != -1)
                Records(1, V(at), 1, at, name);

            Commands(V(at + size), V(at + size * 2), at, name);
            Expression(V(at + size * 5), V(at + size * 6), at, $"{name} has a condition");
            Conditions(V(at + size * 3), V(at + size * 4), at, name);
            openConditions.Remove(at);
        }

        private void Commands(long offset, long count, long from, string name)
        {
            if (!Records(3, offset, count, from, name))
                return;

            for (var i = 0L; i < count; i++)
            {
                var at = start + offset + i * sizes[3];
                var (bank, id, args, argCount) = (f.I32(at), f.I32(at + 4), V(at + 8), V(at + 8 + size));
                var command = $"{name} has a command ({bank}:{id})";

                if (bank is < 1 or > 7)
                {
                    r.Wrong("ESD-Bank", at, $"{command} in a bank the game doesn't know. It would skip it.");
                    continue;
                }

                // Bank 4 and 5 use their first arguments without a look at the count (ER 14208C690)
                var needed = bank switch { 4 => 2, 5 => 1, _ => 0 };

                if (argCount < needed)
                    r.Fatal("ESD-Arguments", at, $"{command} with {argCount} arguments, but it needs {needed}. The game doesn't check this and will likely crash.");
                else if (bank != 6 && bank != 7 && argCount - (bank == 5 ? 1 : 0) > r.Game.EsdMaxArguments)
                    r.Fatal("ESD-Arguments", at, $"{command} with {argCount} arguments, but the game only has room for {r.Game.EsdMaxArguments}. It would write over other data, and likely crash.");

                if (bank == 6)
                    calls.Add((at, id, name));

                if (Records(4, args, argCount, at, command))
                    for (var a = 0L; a < argCount; a++)
                        Expression(V(start + args + a * sizes[4]), V(start + args + a * sizes[4] + size), start + args + a * sizes[4], $"{command}, argument {a + 1},");
            }
        }

        /// <summary>
        /// Runs the expression without its values, for what it does to the stack. The game goes by the end mark, not by the length
        /// </summary>
        private void Expression(long offset, long length, long from, string what)
        {
            if (offset == -1 || length == 0)
            {
                r.Wrong("ESD-Expression", from, $"{what} without an expression. The game would use a value left in memory.");
                return;
            }

            if (!Inside(offset, length))
            {
                r.Fatal("ESD-Data", from, $"{what} with an expression outside the file. The game doesn't check this and will likely crash.");
                return;
            }

            var (at, stop, depth, most, tooFew) = (start + offset, start + offset + length, 0, 0, false);

            while (true)
            {
                if (at >= stop)
                {
                    r.Fatal("ESD-Expression", from, $"{what} with an expression that has no end mark. The game would go on into the data after it, and may crash.");
                    return;
                }

                var op = f.U8(at++);

                if (op == 0xA1)
                    break;

                var (take, give, more) = op switch
                {
                    < 0x80 => (0, 1, 0),
                    0x80 or 0x82 => (0, 1, 4),
                    0x81 => (0, 1, 8),
                    0x83 or 0xB8 => (1, 1, 0),
                    >= 0x84 and <= 0x8B => (op - 0x83, 1, 0),           // A function's ID and 0 to 7 arguments
                    0x8C or >= 0x8E and <= 0x96 or 0x98 or 0x99 => (2, 1, 0),
                    0x8D or 0x9A or 0xB7 or >= 0xA7 and <= 0xAE => (1, 1, 0),
                    0xA2 or 0xA6 => (0, 0, 0),
                    >= 0xAF and <= 0xB6 or 0xB9 or 0xBA => (0, 1, 0),
                    0xA5 => (0, 1, Text(at, stop)),
                    _ => (-1, 0, 0),
                };

                if (op == r.Game.EsdMissingOp)
                {
                    r.Fatal("ESD-Expression", from, $"{what} with an expression that uses 0x{op:X2}, which the game doesn't have. It will crash there.");
                    return;
                }

                if (take < 0)
                    return;                 // Works in the game, but what it does to the stack is not known

                tooFew |= depth < take;
                depth = Math.Max(0, depth - take) + give;
                most = Math.Max(most, depth);
                at += more;
            }

            if (tooFew || depth == 0)
                r.Wrong("ESD-Expression", from, $"{what} with an expression that uses more values than it has. The game would use what is left in memory.");
            else if (most > StackSize)
                r.Fatal("ESD-Expression", from, $"{what} with an expression that holds {most} values at once, but the game has room for {StackSize}. It would write over other data, and likely crash.");
        }

        private int Text(long at, long stop)
        {
            for (var end = at; end + 1 < stop; end += 2)
                if (f.U16(end) == 0)
                    return (int)(end - at) + 2;

            return (int)(stop - at);
        }
    }
}
