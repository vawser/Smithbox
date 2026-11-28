using SoulsFormats;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// What applying a merge does to one ESD (Claude/Documentation/ESD Merge Plan.md §7): a new <see cref="ESD.StateGroups"/>
/// and new header fields, swapped in for the old ones, which are kept. Touched machines get new dictionaries; untouched
/// machines and states are the same objects in both. Nothing old is changed in place, so <see cref="Undo"/> is exact
/// and <see cref="Do"/> can run again for redo. Dictionary order is write order, so mine's order is kept and their
/// additions go after their preceding key.
/// </summary>
public sealed class EsdMergeChange : IEsdOp
{
    public ESD Target { get; }

    private readonly Dictionary<long, Dictionary<long, ESD.State>> OldGroups;
    private Dictionary<long, Dictionary<long, ESD.State>> NewGroups;

    private readonly EsdHeader OldHeader;
    private EsdHeader NewHeader;

    // While being built
    private readonly List<KeyValuePair<long, Dictionary<long, ESD.State>>> Machines;
    private readonly Dictionary<long, List<KeyValuePair<long, ESD.State>>> Touched = new();

    public EsdMergeChange(ESD target)
    {
        Target = target;
        OldGroups = target.StateGroups;
        OldHeader = EsdHeader.Of(target);
        NewHeader = OldHeader;
        Machines = OldGroups.ToList();
    }

    public void SetHeader(ESD from) => NewHeader = EsdHeader.Of(from);

    public bool HasMachine(long id) => Machines.Any(m => m.Key == id);

    /// <summary>The machine as built so far (null when it isn't there)</summary>
    public IEnumerable<KeyValuePair<long, ESD.State>> MachineStates(long id)
    {
        if (Touched.TryGetValue(id, out var list))
            return list;
        var i = Machines.FindIndex(m => m.Key == id);
        return i < 0 ? null : Machines[i].Value;
    }

    public IEnumerable<long> MachineIds => Machines.Select(m => m.Key);

    /// <summary>Sets a whole machine (replacing one with the id where it is, else after the first of preceding)</summary>
    public void SetMachine(long id, Dictionary<long, ESD.State> states, IReadOnlyList<long> preceding)
    {
        Touched.Remove(id);
        Put(Machines, id, states, preceding);
    }

    public void RemoveMachine(long id)
    {
        Touched.Remove(id);
        Machines.RemoveAll(m => m.Key == id);
    }

    /// <summary>Sets a state of an existing machine (where it is, else after the first of preceding)</summary>
    public void SetState(long machine, long id, ESD.State state, IReadOnlyList<long> preceding)
    {
        Put(Edit(machine), id, state, preceding);
    }

    public void RemoveState(long machine, long id) => Edit(machine).RemoveAll(s => s.Key == id);

    private List<KeyValuePair<long, ESD.State>> Edit(long machine)
    {
        if (!Touched.TryGetValue(machine, out var list))
        {
            var i = Machines.FindIndex(m => m.Key == machine);
            Touched[machine] = list = Machines[i].Value.ToList();
        }
        return list;
    }

    private static void Put<T>(List<KeyValuePair<long, T>> list, long id, T value, IReadOnlyList<long> preceding)
    {
        var at = list.FindIndex(e => e.Key == id);
        if (at >= 0)
        {
            list[at] = new(id, value);
            return;
        }

        list.Insert(InsertIndex(list, preceding ?? System.Array.Empty<long>()), new(id, value));
    }

    /// <summary>After the first of <paramref name="preceding"/> the list has; first when they put it first; else last</summary>
    private static int InsertIndex<T>(List<KeyValuePair<long, T>> list, IReadOnlyList<long> preceding)
    {
        if (preceding.Count == 0)
            return 0;

        foreach (var id in preceding)
        {
            var i = list.FindIndex(e => e.Key == id);
            if (i >= 0)
                return i + 1;
        }

        return list.Count;
    }

    /// <summary>Builds the new dictionaries; call once, after the last change</summary>
    public void Finish()
    {
        NewGroups = new Dictionary<long, Dictionary<long, ESD.State>>(Machines.Count);
        foreach (var (id, states) in Machines)
        {
            if (Touched.TryGetValue(id, out var list))
            {
                var d = new Dictionary<long, ESD.State>(list.Count);
                foreach (var (sid, s) in list)
                    d[sid] = s;
                NewGroups[id] = d;
            }
            else
            {
                NewGroups[id] = states;
            }
        }
    }

    public void Do()
    {
        if (NewGroups == null)
            Finish();
        Target.StateGroups = NewGroups;
        NewHeader.ApplyTo(Target);
    }

    public void Undo()
    {
        Target.StateGroups = OldGroups;
        OldHeader.ApplyTo(Target);
    }

    private readonly record struct EsdHeader(int DarkSoulsCount, string Name, int Unk70, int Unk74, int Unk78, int Unk7C)
    {
        public static EsdHeader Of(ESD e) => new(e.DarkSoulsCount, e.Name, e.Unk70, e.Unk74, e.Unk78, e.Unk7C);

        public void ApplyTo(ESD e)
        {
            e.DarkSoulsCount = DarkSoulsCount;
            e.Name = Name;
            e.Unk70 = Unk70;
            e.Unk74 = Unk74;
            e.Unk78 = Unk78;
            e.Unk7C = Unk7C;
        }
    }
}
