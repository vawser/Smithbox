#nullable enable

using System.Globalization;

namespace Andre.Formats.GameRead;

/// <summary>
/// Effects (FXR) as the games from Dark Souls III on read them. These games check each file themselves and refuse it as a whole.
/// Elden Ring: 1420FF330 (header), 1420FF540 (turns offsets into pointers), 142128650 (the check), 1420C9D00 and 1420CFF30 (tables of
/// curve and modifier types), 1420DEC60 (what each action type needs), 1420E1000 and 1420E1450 (build the effect from its nodes),
/// 142107B60 and 1421077D0 (state conditions).
/// Evidence: Claude/Documentation/File Read Rules (ER)/10. Effects (FXR and FFX).md
/// </summary>
public sealed class FxrGameReader : IGameFileReader
{
    private const int StateList = 0, States = 1, Conditions = 2, Nodes = 3, Configs = 4, Actions = 5, Properties = 6, Modifiers = 7, ModifierProperties = 8, Blocks = 9, Values = 10;
    private static readonly int[] Sizes = [0x10, 0x10, 0x60, 0x30, 0x20, 0x40, 0x28, 0x20, 0x18, 0x10, 4];
    private static readonly string[] Names = ["state lists", "states", "conditions", "nodes", "configs", "actions", "properties", "modifiers", "modifier properties", "value blocks", "values"];

    public bool Handles(string name, GameFile f) => name.EndsWith(".fxr", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Fxr is { } own)
            new Reading(f, r, own).Run(name);
    }

    /// <summary>The effect ID the games take from a file name: "f", then digits (ER 140D9C570)</summary>
    internal static int? IdOf(string path)
    {
        var name = path[(path.LastIndexOfAny(['\\', '/']) + 1)..];
        var end = name.IndexOf('.');
        return end > 1 && name[0] is 'f' or 'F' && int.TryParse(name.AsSpan(1, end - 1), NumberStyles.None, CultureInfo.InvariantCulture, out var id) ? id : null;
    }

    private sealed class Reading(GameFile f, GameReadReport r, FxrRules own)
    {
        private readonly long[] starts = new long[11];
        private readonly long[] counts = new long[11];
        private readonly HashSet<long> seen = [];
        private bool refused;

        public void Run(string name)
        {
            if (!f.Has(0, own.Version == 4 ? 0x70 : 0x88) || f.U32(0) != 0x00525846 || f.U8(8) != 1)     // "FXR\0"
            {
                r.Fatal("FXR-Format", 0, "This is not an effect file of this game. The game would refuse it.");
                return;
            }

            if (f.U16(6) != own.Version)
            {
                r.Fatal("FXR-Version", 6, $"The file has format version {f.U16(6)}, but {r.Game.Name} only takes {own.Version}. The game would refuse it, and the effect wouldn't show.");
                return;
            }

            for (var i = 0; i < 11; i++)
            {
                (starts[i], counts[i]) = (f.U32(0x10 + i * 8), f.U32(0x14 + i * 8));

                if (!f.Has(starts[i], counts[i] * Sizes[i]))
                {
                    r.Fatal("FXR-Data", 0x10 + i * 8, $"The list of {Names[i]} doesn't fit in the file. The game doesn't check this and will likely crash.");
                    return;
                }
            }

            // Lists of effect IDs and the like. Nothing that loads or plays an effect was seen reading them.
            for (var i = 0x70; own.Version > 4 && i < 0x88; i += 8)
                if (!f.Has(f.U32(i), f.U32(i + 4) * 4L))
                    r.Notice("FXR-End", i, "The file is cut short: one of its last lists doesn't fit. The game doesn't seem to use it.");

            Lists();
            if (refused) return;

            CheckId(name);

            // More than one version of the effect: the game picks one by a setting (ER 1420FB6E0, 1420FB780)
            var versions = Math.Max(1L, f.U32(0x68));

            if (counts[Nodes] < versions || counts[StateList] < versions)
            {
                r.Fatal("FXR-Data", 0x68, "The effect has no first node or no list of states. The game doesn't check this and will likely crash.");
                return;
            }

            for (var v = 0L; v < versions; v++)
            {
                var root = starts[Nodes] + v * 0x30;

                if (f.U16(root) != 2000)
                    r.Fatal("FXR-Root", root, $"The first node has type {f.U16(root)}, but the game only plays an effect that starts with a node of type 2000. The effect won't show.");
                else
                    Node(root);

                CheckStates(starts[StateList] + v * 0x10);
            }
        }

        private void CheckId(string name)
        {
            var id = f.I32(0xC);
            var named = IdOf(name);
            var used = named ?? id;

            if (used is 0 or (>= 2000 and < 3000))                       // ER 1420E1000, but not 142109630. The games have some of these.
                r.Notice("FXR-Id", 0xC, $"The effect has the ID {used}. The game doesn't play the IDs 0 and 2000 to 2999 on their own, only as part of another effect.");
            else if (named is { } n && n != id)
                r.Notice("FXR-Id", 0xC, $"The file is named for effect {n}, but says it is effect {id}. The game goes by the name.");
        }

        /// <summary>What the game checks itself, list by list (ER 142128650)</summary>
        private void Lists()
        {
            for (var i = 0L; i < counts[StateList] && !refused; i++)
                Part(starts[StateList] + i * 0x10, 8, 4, States, "A list of states");

            for (var i = 0L; i < counts[Properties] && !refused; i++)
            {
                var at = starts[Properties] + i * 0x28;
                if (Curve(at)) Part(at, 0x18, 0x20, Modifiers, "A property");
            }

            for (var i = 0L; i < counts[Modifiers] && !refused; i++)
            {
                var at = starts[Modifiers] + i * 0x20;
                if (Part(at, 0x10, 8, Values, "A modifier") && Part(at, 0x18, 0xC, ModifierProperties, "A modifier")) Modifier(at);
            }

            for (var i = 0L; i < counts[ModifierProperties] && !refused; i++)
                Curve(starts[ModifierProperties] + i * 0x18);

            for (var i = 0L; i < counts[Nodes] && !refused; i++)
            {
                var at = starts[Nodes] + i * 0x30;
                _ = Part(at, 0x18, 8, Configs, "A node") && Part(at, 0x20, 0xC, Actions, "A node") && Part(at, 0x28, 0x10, Nodes, "A node");
            }

            for (var i = 0L; i < counts[Configs] && !refused; i++)
            {
                var at = starts[Configs] + i * 0x20;
                _ = Part(at, 0x10, 8, Configs, "A config") && Part(at, 0x18, 0xC, Actions, "A config");
            }

            for (var i = 0L; i < counts[Actions] && !refused; i++)
                Action(starts[Actions] + i * 0x40);

            // The game doesn't check these two
            for (var i = 0L; i < counts[States] && !refused; i++)
                Part(starts[States] + i * 0x10, 8, 4, Conditions, "A state");

            for (var i = 0L; i < counts[Blocks] && !refused; i++)
                Part(starts[Blocks] + i * 0x10, 0, 8, Values, "A value block");
        }

        /// <summary>A record's own part of a list: an offset and a count</summary>
        private bool Part(long at, int offset, int count, int list, string what, long more = 0)
        {
            var from = f.I64(at + offset);
            var n = f.U32(at + count) + more;
            if (from == 0 ? n == 0 : from >= starts[list] && (from - starts[list]) % Sizes[list] == 0 && n <= counts[list] && from + n * Sizes[list] <= starts[list] + counts[list] * Sizes[list]) return true;
            Refuse("FXR-Data", at + offset, $"{what} points to {n} {Names[list]} that are not in the file's list of them.");
            return false;
        }

        private void Refuse(string rule, long at, string why)
        {
            refused = true;
            r.Fatal(rule, at, $"{why} The game refuses the whole file, or crashes, and the effect won't show.");
        }

        private bool Curve(long at)
        {
            if (!Part(at, 0x10, 8, Values, "A property")) return false;

            int type = f.U16(at), channels = (type & 0xF) + 1, kind = type >> 4 & 0xF;
            long n = f.U32(at + 8), values = f.I64(at + 0x10);

            if (channels > 4 || (type & ~0x1073) != 0 || kind > (own.SplitCurves ? 7 : 6) || (type & 0x1000) != 0 && kind < 3)
            {
                Refuse("FXR-Property", at, $"A property has type 0x{type:X}, which {r.Game.Name} doesn't know.");
                return false;
            }

            if (kind < 3) return true;

            // Constants, then the number of keys (one for each channel in kind 7), smallest and largest values, then the keys
            long head = kind == 7 ? channels * 3 + 1 : channels * 2 + 1;
            var need = head;

            if (n >= head)
                need += kind switch
                {
                    3 or 4 => f.U32(values) * (long)(channels + 1),
                    5 or 6 => f.U32(values) * (long)(channels * 3 + 1),
                    _ => Enumerable.Range(1, channels).Sum(c => (long)f.U32(values + c * 4)) * 4,
                };

            if (n == need) return true;
            Refuse("FXR-Property", at, n < head ? $"A property of type 0x{type:X} has {n} values, but needs at least {head}." : $"A property of type 0x{type:X} has {n} values, but {need} go with its number of keys.");
            return false;
        }

        private void Modifier(long at)
        {
            int type = f.U16(at), channels = (type & 0xF) + 1;

            if (channels > 4 || !own.ModifierKinds.Contains(type >> 4))
            {
                Refuse("FXR-Modifier", at, $"A modifier has type 0x{type:X}, which {r.Game.Name} doesn't know.");
                return;
            }

            var (values, properties) = (type >> 4) switch { 0xD05 or 0xF05 => (channels * 2, 0), 0xD08 => (channels * 3, 0), _ => (1, 1) };

            if (f.U32(at + 8) < values || f.U32(at + 0xC) < properties)
                Refuse("FXR-Modifier", at, $"A modifier of type 0x{type:X} has {f.U32(at + 8)} values and {f.U32(at + 0xC)} properties, but needs at least {values} and {properties}.");
        }

        private void Action(long at)
        {
            int type = f.U16(at);
            uint values = f.U32(at + 8), blocks = f.U32(at + 0xC), properties = f.U32(at + 0x10);

            if (!Part(at, 0x20, 8, Values, $"An action of type {type}", f.U32(at + 0x14)) ||
                !Part(at, 0x28, 0xC, Blocks, $"An action of type {type}", f.U32(at + 0x18)) ||
                !Part(at, 0x30, 0x10, Properties, $"An action of type {type}", f.U32(at + 0x1C)) || type == 0)
                return;

            // The game skips a type its list doesn't have, and many of its own effects use some: whatever uses those reads them itself
            if (own.Actions.TryGetValue(type, out var need) && (values < need.Values || blocks < need.Blocks || properties < need.Properties))
                Refuse("FXR-Action", at, $"An action of type {type} has {values} values, {blocks} value blocks and {properties} properties, but {r.Game.Name} needs at least {need.Values}, {need.Blocks} and {need.Properties}.");
        }

        private void Node(long at)
        {
            var open = new Stack<long>([at]);

            while (open.TryPop(out at))
            {
                if (!seen.Add(at))
                {
                    r.Fatal("FXR-SharedNode", at, "A node is below itself, or in two places. If it is below itself, the game never finishes loading the effect.");
                    continue;
                }

                int type = f.U16(at);

                if (type != 2000)
                {
                    if (type is not (2001 or 2002 or 2200 or 2202))      // ER 1420E1450
                    {
                        r.Wrong("FXR-NodeType", at, $"A node has type {type}, which the game doesn't know. The node and everything below it won't show.");
                        continue;
                    }

                    if (!FirstAction(at, type)) continue;
                }

                for (var i = f.U32(at + 0x10); i-- > 0;)
                    open.Push(f.I64(at + 0x28) + i * 0x30L);
            }
        }

        /// <summary>The game uses the first action of a node without a check</summary>
        private bool FirstAction(long at, int type)
        {
            var action = f.I64(at + 0x20);
            var has = f.U32(at + 0xC) > 0;

            if (type == 2001)                                            // ER 1421099D0
            {
                if (has && f.U32(action + 8) > 0) return true;
                r.Fatal("FXR-Reference", at, "A node that shows another effect doesn't say which. The game will likely crash when it plays this effect.");
                return false;
            }

            if (!has || f.U32(action + 0xC) == 0)                        // ER 1420D49B0
            {
                r.Fatal("FXR-StateMap", at, $"A node of type {type} doesn't say which config each state uses. The game will likely crash when it plays this effect.");
                return false;
            }

            var block = f.I64(action + 0x28);
            var states = f.U32(block + 8);

            if (states == 0)                                             // ER 1420D3D10
            {
                r.Wrong("FXR-StateMap", at, $"A node of type {type} has an empty list of configs for its states. The node and everything below it won't show.");
                return false;
            }

            for (var i = 0L; i < states; i++)
                if (f.U32(f.I64(block) + i * 4) is var config && config < states && config >= f.U32(at + 8))   // ER 1420D63E0 compares with the wrong count
                    r.Wrong("FXR-StateMap", f.I64(block) + i * 4, $"State {i} of a node uses config {config}, but the node has {f.U32(at + 8)}. The game doesn't check this, and reads whatever follows.");

            return true;
        }

        private void CheckStates(long list)
        {
            if (f.U32(list + 4) == 0)
                r.Wrong("FXR-NoState", list, "The effect has no states. The game ends it as soon as it starts.");

            for (var i = 0L; i < f.U32(list + 4); i++)
            {
                var state = f.I64(list + 8) + i * 0x10;

                for (var c = 0L; c < f.U32(state + 4); c++)
                {
                    var at = f.I64(state + 8) + c * 0x60;

                    if (f.U16(at) > 11)                                  // ER 142107DE0
                        r.Wrong("FXR-Condition", at, $"A condition of state {i} compares in a way the game doesn't know ({f.U16(at)}). It is never true.");

                    foreach (var side in (long[])[at + 0x10, at + 0x38])
                        if (f.I16(side) is -4 or -3 && !(f.I64(side + 0x10) is > 0 and var value && f.Has(value, 4)))   // ER 1421077D0
                            r.Fatal("FXR-Condition", side, $"A condition of state {i} needs a value, but has none. The game will likely crash when it plays this effect.");
                }
            }
        }
    }
}

/// <summary>What only shows with the whole archive: the game doesn't load an effect without a resource list of the same name (ER 140D93B00, 140CE7950)</summary>
public sealed class FfxbndGameReader : IGameFileReader
{
    public bool Handles(string name, GameFile f) => name.EndsWith(".ffxbnd", StringComparison.OrdinalIgnoreCase) && AnibndFile.Handles(".anibnd", f);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Fxr is not { ResourceLists: true }) return;
        var files = AnibndFile.Read(f);
        var lists = files.Where(x => x.Name.EndsWith(".ffxreslist", StringComparison.OrdinalIgnoreCase)).Select(x => FxrGameReader.IdOf(x.Name)).ToHashSet();

        foreach (var x in files.Where(x => x.Name.EndsWith(".fxr", StringComparison.OrdinalIgnoreCase)))
            if (FxrGameReader.IdOf(x.Name) is not { } id)
                r.Wrong("FXR-Name", x.Data, $"{x.Name} is not named like an effect (\"f\", then the ID as digits). The game can't load it.");
            else if (!lists.Contains(id))
                r.Wrong("FXR-ResourceList", x.Data, $"{x.Name} has no resource list (f{id:D9}.ffxreslist) in this archive. The game doesn't load the effect without one, so it won't show.");
    }
}

/// <summary>What a game's effect reader takes</summary>
/// <param name="Version">The format version, the only one the game takes</param>
/// <param name="Table">Every action type the game knows, with the least number of values, value blocks and properties it needs</param>
/// <param name="ModifierKinds">The modifier types without their last digit, which is the number of channels less one</param>
/// <param name="SplitCurves">Whether the game knows curve kind 7, with keys for each channel</param>
/// <param name="ResourceLists">Whether the game needs a .ffxreslist beside each effect</param>
public sealed record FxrRules(int Version, string Table, IReadOnlyList<int> ModifierKinds, bool SplitCurves, bool ResourceLists)
{
    public IReadOnlyDictionary<int, (uint Values, uint Blocks, uint Properties)> Actions { get; } = Table.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Split([':', '/']))
        .ToDictionary(x => int.Parse(x[0], CultureInfo.InvariantCulture), x => (uint.Parse(x[1], CultureInfo.InvariantCulture), uint.Parse(x[2], CultureInfo.InvariantCulture), uint.Parse(x[3], CultureInfo.InvariantCulture)));

    public static readonly FxrRules ER = new(5,
        "1:3/0/4 11:0/0/0 15:0/0/1 34:1/0/6 35:6/0/0 36:12/0/0 46:2/0/0 55:2/0/3 60:2/0/3 64:2/0/4 65:3/0/5 83:3/0/5 84:2/0/4 105:3/0/5 106:4/0/6 113:4/0/10 " +
        "120:3/0/3 121:3/0/4 122:4/0/5 123:4/0/9 200:0/0/0 201:0/1/0 300:1/0/4 301:2/0/3 399:0/0/0 400:1/0/0 401:1/0/2 402:1/0/3 403:1/0/1 404:2/0/3 405:2/0/2 " +
        "500:0/0/0 501:0/0/2 502:0/0/3 503:0/0/3 600:5/0/6 601:3/0/8 602:3/0/10 603:18/0/25 604:17/0/42 605:20/0/27 606:17/0/16 607:14/0/17 608:5/0/10 " +
        "609:2/0/10 731:1/0/2 732:2/0/2 733:1/0/2 734:2/0/2 10000:161/0/21 10001:161/0/21 10008:102/0/14 10009:102/0/14 10012:14/0/16 10014:57/0/12 " +
        "10015:17/0/18 10300:61/0/1 10301:39/0/1 10303:52/0/4 11000:19/0/11 20000:29/0/2",
        [0xD05, 0xF05, 0xE06, 0xE07, 0xD08], false, true);

    public static readonly FxrRules NR = new(5,
        "1:3/0/4 11:0/0/0 15:0/0/1 34:1/0/6 35:6/0/0 36:12/0/0 46:2/0/0 60:2/0/3 64:2/0/4 65:3/0/5 75:3/0/0 81:2/0/0 83:3/0/5 84:2/0/4 105:3/0/5 106:4/0/6 " +
        "120:3/0/3 121:3/0/4 122:4/0/5 123:4/0/9 200:0/0/0 201:0/1/0 301:2/0/3 399:0/0/0 400:1/0/0 401:1/0/2 402:1/0/3 403:1/0/1 404:2/0/3 405:2/0/2 500:0/0/0 " +
        "501:0/0/2 502:0/0/3 503:0/0/3 600:5/0/6 601:3/0/8 602:3/0/10 603:18/0/25 604:17/0/42 605:20/0/27 606:17/0/16 607:14/0/17 608:5/0/10 609:2/0/10 " +
        "731:1/0/2 732:2/0/2 733:1/0/2 734:2/0/2 800:4/0/0 801:5/0/0 802:6/0/0 803:6/0/0 10000:161/0/21 10001:161/0/21 10008:102/0/14 10009:102/0/14 " +
        "10012:14/0/16 10013:5/0/0 10014:57/0/12 10015:17/0/18 10200:9/0/0 10300:61/0/1 10302:7/0/0 10303:52/0/4 11000:19/0/11 20000:66/0/6",
        [0xD05, 0xF05, 0xE06, 0xE07, 0xD08], true, true);

    public static readonly FxrRules AC6 = new(5,
        "1:3/0/4 11:0/0/0 15:0/0/1 34:1/0/6 35:6/0/0 36:12/0/0 46:2/0/0 55:2/0/3 60:2/0/3 64:2/0/4 65:3/0/5 83:3/0/5 84:2/0/4 105:3/0/5 106:4/0/6 113:4/0/10 " +
        "120:3/0/3 121:3/0/4 122:4/0/5 123:4/0/9 200:0/0/0 201:0/1/0 300:1/0/4 301:2/0/3 399:0/0/0 400:1/0/0 401:1/0/2 402:1/0/3 403:1/0/1 404:2/0/3 405:2/0/2 " +
        "500:0/0/0 501:0/0/2 502:0/0/3 503:0/0/3 600:5/0/6 601:3/0/8 602:3/0/10 603:18/0/25 604:17/0/42 605:20/0/27 606:17/0/16 607:14/0/17 608:5/0/10 " +
        "609:2/0/10 731:1/0/2 732:2/0/2 733:1/0/2 734:2/0/2 800:3/0/0 801:4/0/0 802:5/0/0 803:5/0/0 10000:161/0/21 10001:161/0/21 10008:102/0/14 " +
        "10009:102/0/14 10012:14/0/16 10014:57/0/12 10015:17/0/18 10300:61/0/1 10301:39/0/1 10303:52/0/4 11000:19/0/11 20000:66/0/6",
        [0xD05, 0xF05, 0xE06, 0xE07, 0xD08], true, true);

    public static readonly FxrRules SDT = new(5,
        "1:3/0/4 11:0/0/0 15:0/0/1 34:1/0/6 35:6/0/0 36:12/0/0 46:2/0/0 55:2/0/3 60:2/0/3 64:2/0/4 65:3/0/5 83:3/0/5 84:2/0/4 105:3/0/5 106:4/0/6 113:4/0/10 " +
        "120:3/0/3 121:3/0/4 122:4/0/5 123:4/0/9 200:0/0/0 201:0/1/0 300:1/0/4 301:2/0/3 399:0/0/0 400:1/0/0 401:1/0/2 402:1/0/3 403:1/0/1 404:2/0/3 405:2/0/2 " +
        "500:0/0/0 501:0/0/2 502:0/0/3 503:0/0/3 600:3/0/6 601:1/0/8 602:1/0/10 603:15/0/25 604:14/0/42 605:17/0/27 606:14/0/16 607:12/0/17 608:3/0/10 " +
        "609:2/0/10 731:1/0/2 732:2/0/2 733:1/0/2 734:2/0/2 10000:161/0/21 10003:30/0/10 10008:102/0/14 10012:14/0/16 10014:57/0/12 10300:61/0/1 10301:39/0/1 " +
        "10303:52/0/4 11000:19/0/11",
        [0xD05, 0xF05, 0xE06, 0xE07], false, false);

    public static readonly FxrRules DS3 = new(4,
        "1:3/0/4 11:0/0/0 15:0/0/1 34:1/0/6 35:6/0/0 36:12/0/0 46:2/0/0 55:2/0/3 60:2/0/3 64:2/0/4 65:3/0/5 83:3/0/5 84:2/0/4 105:3/0/5 106:4/0/6 113:4/0/10 " +
        "120:3/0/3 121:3/0/4 122:4/0/5 123:4/0/9 200:0/0/0 201:0/1/0 300:2/0/3 301:2/0/3 399:0/0/0 400:1/0/0 401:1/0/2 402:1/0/3 403:1/0/1 404:2/0/3 500:0/0/0 " +
        "501:0/0/2 502:0/0/3 503:0/0/3 600:5/0/4 601:2/0/7 602:2/0/9 603:17/0/23 604:15/0/41 605:19/0/25 606:16/0/14 607:13/0/16 608:5/0/8 609:2/0/10 " +
        "10000:161/0/21 10002:31/0/11 10003:30/0/10 10008:102/0/14 10012:16/0/14 10300:52/0/1 10301:39/0/1 11000:8/0/8 11002:3/0/6",
        [0xD05, 0xF05, 0xE06], false, false);
}
