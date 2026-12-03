using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace StudioCore.Editors.MapEditor;

public static class MsbUtils
{
    public static void EntitySelectionHandler(MapEditorView view, ViewportSelection selection, Entity entity,
        bool itemSelected, bool isItemFocused, IReadOnlyList<Entity> rangeList = null,
        Func<Entity, bool> isListed = null)
    {
        // Up/Down arrow mass selection
        var arrowKeySelect = false;

        if (isItemFocused && InputManager.HasArrowSelection())
        {
            itemSelected = true;
            arrowKeySelect = true;
        }

        if (itemSelected)
        {
            if (arrowKeySelect)
            {
                if (InputManager.HasCtrlDown() || InputManager.HasShiftDown())
                {
                    selection.AddSelection(entity);
                }
                else
                {
                    selection.ClearSelection();
                    selection.AddSelection(entity);
                }
            }
            else if (InputManager.HasCtrlDown())
            {
                // Toggle Selection
                if (selection.GetSelection().Contains(entity))
                {
                    selection.RemoveSelection(entity);
                }
                else
                {
                    selection.AddSelection(entity);
                }
            }
            else if (selection.GetSelection().Count > 0
                     && InputManager.HasShiftDown())
            {
                // Select Range: within the list the entry is shown in (its section of the tree), so a range never
                // runs into another section; the map's object list has new entries appended at its end
                IReadOnlyList<Entity> entList = rangeList ?? entity.Container.Objects;

                var i2 = IndexIn(entList, entity);

                // The anchor is the earliest selected entry in the same list
                var i1 = -1;

                if (i2 != -1)
                {
                    foreach (var selected in selection.GetFilteredSelection<Entity>())
                    {
                        if (selected == entity)
                            continue;

                        i1 = IndexIn(entList, selected);

                        if (i1 != -1)
                            break;
                    }
                }

                if (i1 != -1 && i2 != -1)
                {
                    var iStart = i1;
                    var iEnd = i2;
                    if (i2 < i1)
                    {
                        iStart = i2;
                        iEnd = i1;
                    }

                    // Only the entries the list shows: those the user's filter hides stay unselected
                    for (var i = iStart; i <= iEnd; i++)
                    {
                        if (isListed == null || isListed(entList[i]))
                        {
                            selection.AddSelection(entList[i]);
                        }
                    }
                }
                else
                {
                    selection.AddSelection(entity);
                }
            }
            else
            {
                // Exclusive Selection
                selection.ClearSelection();
                selection.AddSelection(entity);
            }
        }
    }

    private static int IndexIn(IReadOnlyList<Entity> list, Entity entity)
    {
        for (var i = 0; i < list.Count; i++)
        {
            if (list[i] == entity)
                return i;
        }

        return -1;
    }

    /// <summary>
    /// Whether a reference holding <paramref name="name" /> of <paramref name="refType" /> points at the entry. The
    /// attribute's list counts (parts, regions or events), not its exact subtype, as SoulsFormats resolves it
    /// (see MsbNaming.CanReferTo): a DS1 object's CollisionName may name a map piece.
    /// </summary>
    public static bool Matches(string name, Type refType, IMsbEntry entry)
    {
        if (entry == null)
            return false;

        return entry.Name == name && MsbNaming.CanReferTo(refType, entry);
    }

    // Reading attributes is slow, and a type's references never change
    private static readonly ConcurrentDictionary<Type, (PropertyInfo, MSBReference)[]> MsbReferenceProperties = new();

    private static (PropertyInfo, MSBReference)[] FindMsbReferenceProperties(Type type)
    {
        return type.GetProperties()
            .Select(property => (property, property.GetCustomAttribute<MSBReference>()))
            .Where(e => e.Item2 != null)
            .ToArray();
    }

    /// <summary>
    /// This will yield the value and a setter for that value for each field in `entry` that's a MSBReference
    /// </summary>
    /// <param name="entry"></param>
    /// <returns></returns>
    public static IEnumerable<(string, Type, Action<string>)> GetMsbReferences(IMsbEntry entry)
    {
        if(entry == null) 
            yield break;

        foreach (var (property, msbReference) in MsbReferenceProperties.GetOrAdd(entry.GetType(), FindMsbReferenceProperties))
        {
            var value = property.GetValue(entry);
            if (value is string[] array)
            {
                var index = 0;
                foreach (var element in array)
                {
                    yield return (array[index], msbReference.ReferenceType, (newName) => array[index] = newName);
                    index += 1;
                }
            }
            else if (value is string str)
            {
                yield return (str, msbReference.ReferenceType, (newName) => property.SetValue(entry, newName));
            }
        }
    }

    /// <summary>
    /// Renames the target, and every reference to it within 'entries'
    /// </summary>
    public static void RenameWithRefs(IEnumerable<IMsbEntry> entries, IMsbEntry target, string newName)
    {
        foreach (var entry in entries)
        {
            foreach (var (current, type, set) in GetMsbReferences(entry))
            {
                if (Matches(current, type, target)) { set(newName); }
            }
        }
        target.Name = newName;
    }

    /// <summary>
    /// Prepends 'prefix' to the name of every entry, and to every reference between them.
    /// Equivalent to calling RenameWithRefs on each entry, without searching all of them for each rename.
    /// </summary>
    public static void PrefixNamesWithRefs(IReadOnlyCollection<IMsbEntry> entries, string prefix)
    {
        var entriesByName = entries.ToLookup(e => e.Name);

        foreach (var entry in entries)
        {
            foreach (var (current, type, set) in GetMsbReferences(entry))
            {
                if (entriesByName[current].Any(target => Matches(current, type, target)))
                {
                    set(prefix + current);
                }
            }
        }

        foreach (var entry in entries)
        {
            entry.Name = prefix + entry.Name;
        }
    }

    /// <summary>
    /// Empties out every reference in 'obj' that's not pointing to an entity that's part of 'entities'
    /// </summary>
    public static void StripMsbReference(IEnumerable<IMsbEntry> entities, IMsbEntry obj)
    {
        foreach (var (current, type, set) in GetMsbReferences(obj))
        {
            if (current is null or "") 
                continue;

            if (!entities.Any((ent) => Matches(current, type, ent)))
                set(null);
        }
    }

    /// <summary>
    /// Gets the full list of maps in the game. 
    /// Basically if there's an msb for it, it will be in this list.
    /// </summary>
    /// <returns></returns>
    public static List<string> GetFullMapList(ProjectEntry project)
    {
        List<string> mapList = new();

        if (project.Handler.MapEditor != null)
        {
            foreach (var entry in project.Locator.MapFiles.Entries)
            {
                mapList.Add(entry.Filename);
            }
        }

        return mapList;
    }
}