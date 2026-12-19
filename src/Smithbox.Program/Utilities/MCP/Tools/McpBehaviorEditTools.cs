using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.HavokEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;
using static StudioCore.Utilities.MCP.Tools.McpBehaviorTools;
using HavokPlacement = StudioCore.Editors.HavokEditor.HavokBehaviorOperations.HavokPlacement;
using PlacementKind = StudioCore.Editors.HavokEditor.HavokBehaviorOperations.PlacementKind;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools that build new behavior flows in a Havok behavior graph: events and variables, new states (New Action,
/// clone), transitions, selectors and state machines (duplicate), clips, modifiers, variable bindings, links between
/// objects, deletes, and the paired HKS action scripts. Every edit is one of the Behavior Editor's own operations
/// (HavokBehaviorOperations, the same ones its right-click menus run), so new objects copy what the game's own objects
/// have, and each edit is one undo step on the Behavior Editor's active view.
/// </summary>
[McpServerToolType]
public static partial class McpBehaviorEditTools
{
    private const int MaxScriptLines = 2000;
    private static readonly TimeSpan ScriptLoadTimeout = TimeSpan.FromSeconds(60);

    private static readonly Dictionary<string, string> VariableTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bool"] = "VARIABLE_TYPE_BOOL",
        ["int8"] = "VARIABLE_TYPE_INT8",
        ["int16"] = "VARIABLE_TYPE_INT16",
        ["int32"] = "VARIABLE_TYPE_INT32",
        ["int"] = "VARIABLE_TYPE_INT32",
        ["real"] = "VARIABLE_TYPE_REAL",
        ["float"] = "VARIABLE_TYPE_REAL",
        ["pointer"] = "VARIABLE_TYPE_POINTER",
        ["vector3"] = "VARIABLE_TYPE_VECTOR3",
        ["vector4"] = "VARIABLE_TYPE_VECTOR4",
        ["quaternion"] = "VARIABLE_TYPE_QUATERNION"
    };

    #region Events and variables
    [McpServerTool(Name = "add_behavior_event", Title = "Add a behavior event", Destructive = false, OpenWorld = false)]
    [Description("Adds an event to a behavior graph's event table (its name and event info), as one undoable edit. " +
                 "Transitions fire on events; the action script raises them by name (e.g. ExecEvent(\"W_MyAction\")). " +
                 "Returns the event's index.")]
    public static Task<string> AddBehaviorEvent(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The new event's name, e.g. W_MyAction.")] string name,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var action = HavokBehaviorOperations.AddEvent(g.Context, name?.Trim(), out var index, out var error);
            g.Run(action, error);
            return new { @event = name.Trim(), index };
        });
    }

    [McpServerTool(Name = "add_behavior_variable", Title = "Add a behavior variable", Destructive = false, OpenWorld = false)]
    [Description("Adds a variable to a behavior graph (name, info, bounds when the file has them, initial value), as " +
                 "one undoable edit. Types: bool, int8, int16, int32, real, pointer, vector3, vector4, quaternion. " +
                 "Returns the variable's index. Variables drive object fields through bind_behavior_variable.")]
    public static Task<string> AddBehaviorVariable(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The new variable's name.")] string name,
        [Description("The variable type, e.g. 'int32' or 'real'.")] string type,
        [Description("Initial value (numbers; vectors and pointers start at zero). Default 0.")] double initialValue = 0,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            if (string.IsNullOrWhiteSpace(type) || !VariableTypes.TryGetValue(type.Trim(), out var typeName))
            {
                typeName = type?.Trim().ToUpperInvariant();
                if (typeName == null || !HavokBehaviorOperations.VariableTypeNames.Contains(typeName))
                    throw Error($"type must be one of: {string.Join(", ", VariableTypes.Keys.Distinct())}.");
            }

            var action = HavokBehaviorOperations.AddVariable(g.Context, name?.Trim(), typeName, initialValue, out var index, out var error);
            g.Run(action, error);
            return new { variable = name.Trim(), type = typeName, index };
        });
    }

    [McpServerTool(Name = "delete_behavior_name", Title = "Delete a behavior event or variable", Destructive = true, OpenWorld = false)]
    [Description("Deletes an event or a variable, as one undoable edit. Deleting an event removes the transitions on " +
                 "it, sets other fields naming it to -1 and moves later event indices down; deleting a variable removes " +
                 "its bindings and moves later variable indices down. Scripts naming it are not changed.")]
    public static Task<string> DeleteBehaviorName(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("'event' or 'variable'.")] string table,
        [Description("The event or variable: its name (name#n for a repeated name) or index.")] string name,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            switch (table?.Trim().ToLowerInvariant())
            {
                case "event" or "events":
                {
                    var index = RequireName(g.Symbols.EventNames, name, "event");
                    g.Run(HavokBehaviorOperations.DeleteEvent(g.Context, index, out var error), error);
                    return new { deleted = $"event {name.Trim()}", index };
                }
                case "variable" or "variables":
                {
                    var index = RequireName(g.Symbols.VariableNames, name, "variable");
                    g.Run(HavokBehaviorOperations.DeleteVariable(g.Context, index, out var error), error);
                    return new { deleted = $"variable {name.Trim()}", index };
                }
                default:
                    throw Error("table must be 'event' or 'variable'.");
            }
        });
    }
    #endregion

    #region States and transitions
    [McpServerTool(Name = "new_behavior_action", Title = "Add a new action state", Destructive = false, OpenWorld = false)]
    [Description("The Behavior Editor's New Action, as one undoable edit: a new state in the template state's state " +
                 "machine, holding a copy of the template's selector (CustomManualSelectorGenerator) retargeted to a new " +
                 "animation ID (its clips become aCCC_<animId>), plus an event and a wildcard transition on it into the new " +
                 "state, copied from the template's own wildcard. Pick a template state that behaves like the new action " +
                 "(e.g. an existing attack). Returns the new state, selector and clips.")]
    public static Task<string> NewBehaviorAction(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The template: a state, or any object inside one (its selector or a clip).")] string template,
        [Description("The new state's name.")] string stateName,
        [Description("The new selector's name.")] string selectorName,
        [Description("The new animation ID (the number after the category, e.g. 3999 for a000_003999).")] long animId,
        [Description("Optional: a new event to create for the wildcard, e.g. W_MyAction.")] string newEvent = null,
        [Description("Optional: an existing event (name or index) for the wildcard, instead of newEvent.")] string @event = null,
        [Description("Add the wildcard transition into the new state. Default true.")] bool addWildcard = true,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var templateObj = g.Node(template).Object;
            var state = HavokBehaviorOperations.FindTemplateState(g.Symbols, templateObj)
                ?? throw Error($"'{template}' is not a state or inside one.");

            var eventIndex = -1;
            string eventName = null;

            if (addWildcard)
            {
                if (string.IsNullOrWhiteSpace(newEvent) == string.IsNullOrWhiteSpace(@event))
                    throw Error("Give either newEvent (to create one) or event (an existing one), or set addWildcard to false.");

                if (!string.IsNullOrWhiteSpace(@event))
                    eventIndex = RequireName(g.Symbols.EventNames, @event, "event");
                else
                    eventName = newEvent.Trim();
            }

            var others = HavokBehaviorOperations.CountSelectorsWithAnimId(g.Symbols, animId);

            var action = HavokBehaviorOperations.NewAction(g.Context, state, stateName, selectorName, animId, addWildcard,
                eventName, eventIndex, out var newSelector, out var error);
            g.Run(action, error);

            g.Refresh();
            var newState = HavokBehaviorOperations.FindTemplateState(g.Symbols, newSelector);
            var clips = (HavokBehaviorSymbols.GetValue(newSelector, "m_generators") as IList)?.Cast<object>()
                .Where(c => c?.GetType().Name == "hkbClipGenerator")
                .Select(c => new { clip = g.RefOf(c), animation = HavokBehaviorSymbols.GetValue(c, "m_animationName") as string })
                .ToList();

            return new
            {
                state = g.RefOf(newState),
                stateId = HavokBehaviorSymbols.GetValue(newState, "m_stateId"),
                selector = g.RefOf(newSelector),
                clips,
                @event = addWildcard ? eventName ?? HavokBehaviorSymbols.GetName(g.Symbols.EventNames, eventIndex) : null,
                note = (others > 0 ? $"{others} other selector(s) already use animation ID {animId}. " : "") +
                       (addWildcard ? "The action script must raise the event for the game to enter the state. " : "") +
                       "The animations themselves (hkx in the anibnd, and their time acts) must exist for the clips to play."
            };
        });
    }

    [McpServerTool(Name = "clone_behavior_state", Title = "Clone a behavior state", Destructive = false, OpenWorld = false)]
    [Description("Copies a state into the same state machine with a new name and the next free state ID, as one undoable " +
                 "edit. Its outgoing transitions are copied; transitions into it aren't (add them with " +
                 "add_behavior_transition). Objects it shares with other states stay shared unless copyShared.")]
    public static Task<string> CloneBehaviorState(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The state to copy (node reference).")] string state,
        [Description("The new state's name.")] string name,
        [Description("Copy objects the state shares with others too. Default false.")] bool copyShared = false,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var stateObj = g.State(state);
            var machine = g.MachineOf(stateObj);

            var action = HavokBehaviorOperations.CloneState(g.Context, machine, stateObj, name?.Trim(), copyShared, out var newState, out var error);
            g.Run(action, error);
            g.Refresh();

            return new { state = g.RefOf(newState), stateId = HavokBehaviorSymbols.GetValue(newState, "m_stateId"), machine = g.RefOf(machine) };
        });
    }

    [McpServerTool(Name = "add_behavior_transition", Title = "Add a behavior transition", Destructive = false, OpenWorld = false)]
    [Description("Adds a transition on an event into a state, as one undoable edit: from one state, or from any state " +
                 "of the machine (a wildcard, when fromState is omitted). The transition copies one from the same list " +
                 "(keeping its blend effect shared). With newEvent the event is created in the same edit.")]
    public static Task<string> AddBehaviorTransition(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The state machine (node reference). Optional when fromState is given.")] string stateMachine = null,
        [Description("Optional: the state the transition leaves from; omit for a wildcard.")] string fromState = null,
        [Description("The target state: its ID or its name in the machine.")] string toState = null,
        [Description("Optional: an existing event (name or index).")] string @event = null,
        [Description("Optional: a new event to create, instead of event.")] string newEvent = null,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            object from = string.IsNullOrWhiteSpace(fromState) ? null : g.State(fromState);
            var machine = from != null ? g.MachineOf(from) : null;

            if (!string.IsNullOrWhiteSpace(stateMachine))
            {
                var given = g.Node(stateMachine).Object;
                if (given.GetType().Name != "hkbStateMachine")
                    throw Error($"'{stateMachine}' is a {given.GetType().Name}, not a state machine.");
                if (machine != null && !ReferenceEquals(machine, given))
                    throw Error($"'{fromState}' is not a state of '{stateMachine}'.");
                machine = given;
            }

            if (machine == null)
                throw Error("Give stateMachine (for a wildcard) or fromState.");

            if (string.IsNullOrWhiteSpace(newEvent) == string.IsNullOrWhiteSpace(@event))
                throw Error("Give either event (an existing one) or newEvent (to create one).");

            var eventIndex = string.IsNullOrWhiteSpace(@event) ? -1 : RequireName(g.Symbols.EventNames, @event, "event");
            var toStateId = StateId(machine, toState);

            var action = HavokBehaviorOperations.AddTransition(g.Context, machine, from, eventIndex,
                string.IsNullOrWhiteSpace(newEvent) ? null : newEvent.Trim(), toStateId, out _, out var error);
            g.Run(action, error);
            g.Refresh();

            return new
            {
                machine = g.RefOf(machine),
                from = from == null ? "wildcard" : g.RefOf(from),
                toStateId,
                toState = HavokBehaviorSymbols.GetStateName(machine, toStateId),
                @event = string.IsNullOrWhiteSpace(newEvent) ? HavokBehaviorSymbols.GetName(g.Symbols.EventNames, eventIndex) : newEvent.Trim()
            };
        });
    }
    #endregion

    #region Generators, clips, modifiers
    [McpServerTool(Name = "duplicate_behavior_generator", Title = "Duplicate a selector or state machine", Destructive = false, OpenWorld = false)]
    [Description("Copies a selector (CustomManualSelectorGenerator, hkbManualSelectorGenerator) or state machine where " +
                 "it is held, as one undoable edit: at the end of the selector list holding it, or in a new state (next " +
                 "free ID, the original's outgoing transitions) when a state holds it. A CustomManualSelectorGenerator " +
                 "given animId has its clips copied and retargeted. When the object is held in several places, pick one " +
                 "with placement (the error lists them).")]
    public static Task<string> DuplicateBehaviorGenerator(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The selector or state machine (node reference).")] string node,
        [Description("The copy's name.")] string name,
        [Description("The new state's name, when a state holds the object.")] string stateName = null,
        [Description("Optional: a new animation ID for a CustomManualSelectorGenerator copy.")] long? animId = null,
        [Description("Copy objects shared with the rest of the file too. Default false.")] bool copyShared = false,
        [Description("Which place to copy into, when there are several. Default 0.")] int placement = 0,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var obj = g.Node(node).Object;
            var where = RequirePlacement(g, obj, placement);

            var action = HavokBehaviorOperations.DuplicateGenerator(g.Context, obj, where, name?.Trim(), stateName?.Trim(),
                copyShared, animId, out var copy, out var error);
            g.Run(action, error);
            g.Refresh();

            var state = where.Kind is PlacementKind.State ? HavokBehaviorOperations.FindTemplateState(g.Symbols, copy) : null;

            return new
            {
                copy = g.RefOf(copy),
                placedIn = where.Kind is PlacementKind.List ? g.RefOf(where.Holder) : g.RefOf(state),
                stateId = state == null ? null : HavokBehaviorSymbols.GetValue(state, "m_stateId")
            };
        });
    }

    [McpServerTool(Name = "add_behavior_clip", Title = "Add a clip to a selector", Destructive = false, OpenWorld = false)]
    [Description("Adds a clip (hkbClipGenerator) to a CustomManualSelectorGenerator for an animation category, as one " +
                 "undoable edit: aCCC_<the selector's animId>. It copies a clip of the selector (or the template clip " +
                 "given), and takes the animation's internal ID from a clip of the same animation or a new animation name " +
                 "entry (DS3: the character file's list, in the same edit).")]
    public static Task<string> AddBehaviorClip(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The CustomManualSelectorGenerator (node reference).")] string selector,
        [Description("Optional: the category (the aCCC part, e.g. 0 or 30); default the one after the selector's highest.")] long? category = null,
        [Description("Optional: a clip to copy settings from (node reference).")] string template = null,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var sel = g.Node(selector).Object;
            if (sel.GetType().Name != "CustomManualSelectorGenerator")
                throw Error($"'{selector}' is a {sel.GetType().Name}, not a CustomManualSelectorGenerator.");

            object templateClip = null;
            if (!string.IsNullOrWhiteSpace(template))
            {
                templateClip = g.Node(template).Object;
                if (templateClip.GetType().Name != "hkbClipGenerator")
                    throw Error($"'{template}' is a {templateClip.GetType().Name}, not a clip.");
            }

            var cat = category ?? HavokBehaviorOperations.GetFreeCategory(sel);

            var action = HavokBehaviorOperations.AddAnimation(g.Context, sel, cat, out var clip, out var error, templateClip);
            g.Run(action, error);
            g.Refresh();

            return new
            {
                clip = g.RefOf(clip),
                animation = HavokBehaviorSymbols.GetValue(clip, "m_animationName") as string,
                category = cat,
                selector = g.RefOf(sel)
            };
        });
    }

    [McpServerTool(Name = "add_behavior_modifier", Title = "Add a modifier", Destructive = false, OpenWorld = false)]
    [Description("Adds a modifier to the end of a modifier list (hkbModifierList), as one undoable edit: a copy of a " +
                 "template modifier, named uniquely. The template is an existing modifier (node reference), or a modifier " +
                 "class name, which copies the first modifier of that class in the file.")]
    public static Task<string> AddBehaviorModifier(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The hkbModifierList (node reference).")] string modifierList,
        [Description("A modifier node reference, or a modifier class name.")] string template,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var list = g.Node(modifierList).Object;
            if (HavokBehaviorSymbols.GetValue(list, "m_modifiers") is not IList)
                throw Error($"'{modifierList}' is a {list.GetType().Name}, not a modifier list.");

            if (string.IsNullOrWhiteSpace(template))
                throw Error("A template is required.");

            var templates = HavokBehaviorOperations.GetModifierTemplates(g.Symbols);
            var templateObj = templates.FirstOrDefault(m => string.Equals(m.GetType().Name, template.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? g.Node(template).Object;

            if (!HavokBehaviorSymbols.IsModifier(templateObj))
                throw Error($"'{template}' is not a modifier. Modifier classes in this file: {string.Join(", ", templates.Select(t => t.GetType().Name))}.");

            var action = HavokBehaviorOperations.AddModifier(g.Context, list, templateObj, out var modifier, out var error);
            g.Run(action, error);
            g.Refresh();

            return new { modifier = g.RefOf(modifier), @class = modifier.GetType().Name, list = g.RefOf(list) };
        });
    }

    [McpServerTool(Name = "bind_behavior_variable", Title = "Bind a variable to a field", Destructive = false, OpenWorld = false)]
    [Description("Makes a variable drive one of an object's own value fields (a variable binding), as one undoable edit. " +
                 "A field already bound has its binding changed. The object gets a binding set if it has none.")]
    public static Task<string> BindBehaviorVariable(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The object (node reference).")] string node,
        [Description("The field to drive, e.g. m_playbackSpeed.")] string field,
        [Description("The variable: its name or index.")] string variable,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var obj = g.Node(node).Object;
            var members = HavokBehaviorOperations.GetBindableMembers(obj);
            var member = members.FirstOrDefault(m => string.Equals(m.Name, field?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw Error($"{obj.GetType().Name} has no bindable field '{field}'. Bindable: {string.Join(", ", members.Select(m => m.Name))}.");

            var index = RequireName(g.Symbols.VariableNames, variable, "variable");
            var typeName = HavokBehaviorOperations.GetVariableTypeName(g.Symbols, index);

            var action = HavokBehaviorOperations.BindVariable(g.Context, obj, member, index, out var error);
            g.Run(action, error);

            return new
            {
                node = g.RefOf(obj),
                field = member.Name,
                variable = HavokBehaviorSymbols.GetName(g.Symbols.VariableNames, index),
                note = HavokBehaviorOperations.IsSuitableVariableType(member.FieldType, typeName)
                    ? null
                    : $"The variable is {typeName}, which may not suit a {member.FieldType.Name} field."
            };
        });
    }
    #endregion

    #region Links and deletes
    [McpServerTool(Name = "link_behavior_node", Title = "Link an object into a field", Destructive = true, OpenWorld = false)]
    [Description("Points a reference field of an object at another existing object, or adds it to a reference list " +
                 "(at the end, or at index), as one undoable edit: e.g. a state's m_generator to a selector, or a " +
                 "selector's m_generators to an existing clip. The child must be of a type the field holds. Inserting " +
                 "into a selector's m_generators before the end moves the indices of the later entries.")]
    public static Task<string> LinkBehaviorNode(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The object holding the field (node reference).")] string parent,
        [Description("The field, e.g. m_generator or m_generators.")] string field,
        [Description("The object to link (node reference).")] string child,
        [Description("For a list: where to insert. Default the end.")] int index = -1,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var parentObj = g.Node(parent).Object;
            var childObj = g.Node(child).Object;
            var (fieldInfo, _) = ResolveField(g.Cache, parentObj, field);
            var value = fieldInfo.GetValue(parentObj);

            if (value is IList list && value is not string)
            {
                var elementType = fieldInfo.FieldType.IsGenericType ? fieldInfo.FieldType.GetGenericArguments()[0] : typeof(object);
                if (!elementType.IsInstanceOfType(childObj))
                    throw Error($"{fieldInfo.Name} holds {elementType.Name}; '{child}' is a {childObj.GetType().Name}.");

                var at = index < 0 || index > list.Count ? list.Count : index;
                g.Run(new HavokAddListEntry(g.Wrapper, fieldInfo, parentObj, childObj, at), null);
                return new { parent = g.RefOf(parentObj), field = fieldInfo.Name, index = at, child = g.RefOf(childObj) };
            }

            if (fieldInfo.FieldType.IsValueType || fieldInfo.FieldType == typeof(string))
                throw Error($"{fieldInfo.Name} is a value field; use set_behavior_node_fields.");

            if (!fieldInfo.FieldType.IsInstanceOfType(childObj))
                throw Error($"{fieldInfo.Name} holds {fieldInfo.FieldType.Name}; '{child}' is a {childObj.GetType().Name}.");

            var old = value;
            g.Run(new HavokChangeField(g.Wrapper, fieldInfo, parentObj, childObj), null);

            return new
            {
                parent = g.RefOf(parentObj),
                field = fieldInfo.Name,
                child = g.RefOf(childObj),
                replaced = old == null ? null : HavokBehaviorSymbols.GetLabel(old)
            };
        });
    }

    [McpServerTool(Name = "unlink_behavior_node", Title = "Unlink an object", Destructive = true, OpenWorld = false)]
    [Description("Removes one reference from a parent to a child (its list entry, or the field set to null), as one " +
                 "undoable edit. An object no longer referenced from anywhere leaves the file.")]
    public static Task<string> UnlinkBehaviorNode(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The parent (node reference).")] string parent,
        [Description("The child (node reference).")] string child,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            var parentObj = g.Node(parent).Object;
            var childObj = g.Node(child).Object;
            var childRef = g.RefOf(childObj);

            g.Run(HavokBehaviorOperations.Unlink(g.Context, parentObj, childObj, out var error), error);
            g.Refresh();

            return new { parent = g.RefOf(parentObj), unlinked = childRef, stillInFile = g.Symbols.Contains(childObj) };
        });
    }

    [McpServerTool(Name = "delete_behavior_objects", Title = "Delete behavior objects", Destructive = true, OpenWorld = false)]
    [Description("Deletes objects, as one undoable edit: selectors, state machines and clips from every place they are " +
                 "held (a selector list entry, or the state holding them, with the transitions into it); a state (when " +
                 "it alone holds its generator); modifiers from their lists; transitions. The start state or a machine's " +
                 "only state can't be deleted.")]
    public static Task<string> DeleteBehaviorObjects(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("The objects (node references).")] List<string> nodes,
        CancellationToken cancellationToken = default)
    {
        return Edit(binder, file, cancellationToken, g =>
        {
            if (nodes == null || nodes.Count == 0)
                throw Error("No objects given.");

            var targets = nodes.Select(n => g.Node(n)).ToList();
            var generators = new List<object>();
            var builders = new List<Func<(EditorAction, string)>>();

            foreach (var target in targets)
            {
                var obj = target.Object;
                var typeName = obj.GetType().Name;

                if (typeName.Contains("TransitionInfo", StringComparison.Ordinal))
                {
                    builders.Add(() => (HavokBehaviorOperations.DeleteTransition(g.Context, obj, out var e), e));
                }
                else if (HavokBehaviorSymbols.IsModifier(obj))
                {
                    builders.Add(() => (HavokBehaviorOperations.DeleteModifier(g.Context, obj, out var e), e));
                }
                else if (typeName is "StateInfo" or "hkbStateMachineStateInfo")
                {
                    var generator = HavokBehaviorSymbols.GetValue(obj, "m_generator");
                    var placements = generator == null ? new List<HavokPlacement>() : HavokBehaviorOperations.FindPlacements(g.Symbols, generator);

                    if (generator == null || placements.Count != 1 || !ReferenceEquals(placements[0].Holder, obj))
                        throw Error($"'{target.Reference}': its generator is also used elsewhere, so delete it by its generator " +
                                    "(which removes every state holding it) or unlink it first.");

                    generators.Add(generator);
                }
                else
                {
                    generators.Add(obj);
                }
            }

            if (generators.Count > 0)
                builders.Insert(0, () => (HavokBehaviorOperations.DeleteGenerators(g.Context, generators, out var e), e));

            var action = HavokBehaviorOperations.Sequence(g.Context, builders, out var errors);

            // All or nothing: Sequence leaves the file as it was when a step fails
            if (errors.Count > 0)
                throw Error(string.Join(" ", errors.Distinct()));

            g.Run(action, "Nothing could be deleted.");

            return new { deleted = targets.Select(t => t.Reference).ToList() };
        });
    }
    #endregion

    #region Scripts
    [McpServerTool(Name = "list_behavior_scripts", Title = "List a behavior graph's scripts", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The HKS action scripts paired with a behavior graph (its own X.hks and its character's cXXXX*.hks), " +
                 "with line counts, functions, unsaved changes and whether each can be saved. Vanilla scripts are " +
                 "decompiled, which can take a few seconds the first time.")]
    public static async Task<string> ListBehaviorScripts(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        CancellationToken cancellationToken = default)
    {
        await WaitForScripts(binder, file, cancellationToken);

        return await McpMainThread.Run(() =>
        {
            var g = Graph.Open(binder, file);

            return ToJson(new
            {
                binder = g.Entry.Filename,
                file = g.Path,
                scripts = g.Scripts().Select(s => new
                {
                    script = s.Name,
                    path = s.Path,
                    error = s.Error,
                    lines = s.Lines.Length,
                    functions = s.Functions.Count,
                    decompiled = s.IsText ? (bool?)null : true,
                    modified = s.IsDirty ? true : (bool?)null,
                    saveProblem = s.IsDirty ? s.SaveProblem() : null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_behavior_script", Title = "Read a behavior script", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("A paired HKS script's text with line numbers, in pages of lines; or, with find, the lines containing " +
                 "a text (e.g. an event name such as W_AttackRightLight1) and the function each is in.")]
    public static async Task<string> GetBehaviorScript(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Script name from list_behavior_scripts, e.g. c0000.hks.")] string script,
        [Description("Optional: only lines containing this text.")] string find = null,
        [Description("First line to return (1-based). Default 1.")] int startLine = 1,
        [Description("Lines to return, at most 2000. Default 2000.")] int lineCount = MaxScriptLines,
        CancellationToken cancellationToken = default)
    {
        await WaitForScripts(binder, file, cancellationToken);

        return await McpMainThread.Run(() =>
        {
            var g = Graph.Open(binder, file);
            var s = g.Script(script);
            var lines = s.Lines;

            if (!string.IsNullOrEmpty(find))
            {
                var hits = new List<object>();
                for (var i = 0; i < lines.Length && hits.Count < 300; i++)
                {
                    if (lines[i].Contains(find, StringComparison.OrdinalIgnoreCase))
                        hits.Add(new { line = i + 1, function = s.FunctionAt(i), text = lines[i].Trim() });
                }

                return ToJson(new { script = s.Name, find, count = hits.Count, hits });
            }

            var start = Math.Clamp(startLine, 1, Math.Max(1, lines.Length));
            var count = Math.Clamp(lineCount, 1, MaxScriptLines);

            return ToJson(new
            {
                script = s.Name,
                totalLines = lines.Length,
                startLine = start,
                endLine = Math.Min(lines.Length, start + count - 1),
                modified = s.IsDirty ? true : (bool?)null,
                text = string.Join("\n", lines.Skip(start - 1).Take(count).Select((l, i) => $"{start + i,5}: {l}"))
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "edit_behavior_script", Title = "Edit a behavior script", Destructive = true, OpenWorld = false)]
    [Description("Changes a paired HKS script, as one undoable edit in the Behavior Editor: replace an exact piece of " +
                 "text (must occur once unless all), or give text to replace the whole script. Saved with the behaviors " +
                 "(save 'behaviors'), as Shift-JIS source text.")]
    public static async Task<string> EditBehaviorScript(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Script name from list_behavior_scripts.")] string script,
        [Description("The exact text to replace (without the line-number prefix).")] string find = null,
        [Description("The new text for find.")] string replace = null,
        [Description("Replace every occurrence of find. Default false.")] bool all = false,
        [Description("Optional: the whole new script, instead of find/replace.")] string text = null,
        CancellationToken cancellationToken = default)
    {
        await McpMainThread.Run(() => { RequireEditsAllowed(); return 0; }, cancellationToken);
        await WaitForScripts(binder, file, cancellationToken);

        return await McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var g = Graph.Open(binder, file);
            var s = g.Script(script);

            // The Script window's unapplied typing first, so it isn't lost
            g.View.PropertyView?.BehaviorView?.ScriptView?.CommitPending();

            if (s.Error != null)
                throw Error($"{s.Name} could not be read: {s.Error}");

            var current = s.Text;
            string updated;
            var replaced = 0;

            if (text != null)
            {
                if (find != null)
                    throw Error("Give either find/replace or text, not both.");
                updated = text.Replace("\r\n", "\n");
            }
            else
            {
                if (string.IsNullOrEmpty(find))
                    throw Error("Give find (and replace), or text.");

                var f = find.Replace("\r\n", "\n");
                for (var i = current.IndexOf(f, StringComparison.Ordinal); i >= 0; i = current.IndexOf(f, i + f.Length, StringComparison.Ordinal))
                    replaced++;

                if (replaced == 0)
                    throw Error($"The text to replace was not found in {s.Name} (case and whitespace must match).");
                if (replaced > 1 && !all)
                    throw Error($"The text occurs {replaced} times in {s.Name}. Give more surrounding text, or set all.");

                updated = current.Replace(f, (replace ?? "").Replace("\r\n", "\n"), StringComparison.Ordinal);
            }

            if (updated == current)
                return ToJson(new { changed = false, message = "The script already has this text." });

            g.Run(new McpScriptEdit(s, g.Havok.Scripts, current, updated), null);

            return ToJson(new
            {
                script = s.Name,
                changed = true,
                replaced = replaced > 0 ? replaced : (int?)null,
                saveProblem = s.SaveProblem()
            });
        }, cancellationToken);
    }

    /// <summary>
    /// A script text edit on the Behavior Editor's undo stack (the scripts keep no history of their own)
    /// </summary>
    private class McpScriptEdit : EditorAction
    {
        private readonly HavokScript Script;
        private readonly HavokScriptIndex Index;
        private readonly string Old;
        private readonly string New;

        public McpScriptEdit(HavokScript script, HavokScriptIndex index, string oldText, string newText)
        {
            Script = script;
            Index = index;
            Old = oldText;
            New = newText;
            DisplayName = $"Script edit: {script.Name}";
        }

        public override ActionEvent Execute()
        {
            Script.Commit(New);
            Index?.Changed();
            return ActionEvent.NoEvent;
        }

        public override ActionEvent Undo()
        {
            Script.Commit(Old);
            Index?.Changed();
            return ActionEvent.NoEvent;
        }
    }

    private static async Task WaitForScripts(string binder, string file, CancellationToken cancellationToken)
    {
        var start = DateTime.UtcNow;

        while (true)
        {
            var ready = await McpMainThread.Run(() =>
            {
                var g = Graph.Open(binder, file);
                return HavokScriptIndex.AllReady(g.Scripts());
            }, cancellationToken);

            if (ready)
                return;

            if (DateTime.UtcNow - start > ScriptLoadTimeout)
                throw Error("The scripts are still being read. Try again in a moment.");

            await Task.Delay(250, cancellationToken);
        }
    }
    #endregion

    #region Graph session
    /// <summary>
    /// One call's view of a behavior graph: the file, its symbols, the operation context, and running an edit
    /// </summary>
    private sealed class Graph
    {
        public ProjectEntry Project;
        public HavokEditorScreen Havok;
        public HavokEditorView View;
        public FileDictionaryEntry Entry;
        public string Path;
        public HavokFileWrapper Wrapper;
        public HavokBehaviorSymbols Symbols;
        public HavokPropertyCache Cache;
        public HavokBehaviorContext Context;
        private List<NodeRef> Refs;

        public static Graph Open(string binder, string file)
        {
            var project = RequireProject();
            var (havok, view) = RequireBehaviorEditor(project);
            var (entry, path, wrapper, symbols) = RequireGraph(project, havok, binder, file);

            var g = new Graph
            {
                Project = project,
                Havok = havok,
                View = view,
                Entry = entry,
                Path = path,
                Wrapper = wrapper,
                Cache = FieldCache(wrapper)
            };

            g.SetSymbols(symbols);
            return g;
        }

        private void SetSymbols(HavokBehaviorSymbols symbols)
        {
            Symbols = symbols;
            Refs = References(symbols);

            var cache = Cache;
            var bank = Havok.HavokBank;
            var entry = Entry;

            Context = new HavokBehaviorContext(Wrapper, symbols, Project)
            {
                Character = () => HavokBehaviorOperations.FindCharacterAnimations(bank, entry, cache.GetCachedHavokFields)
            };
        }

        /// <summary>The symbols again, after an edit added or removed objects</summary>
        public List<NodeRef> Refresh()
        {
            SetSymbols(HavokBehaviorSymbols.Build(Wrapper.Root, Cache.GetCachedHavokFields) ?? Symbols);
            return Refs;
        }

        public NodeRef Node(string node) => RequireNode(Refs, node);

        public string RefOf(object obj)
        {
            if (obj == null)
                return null;
            return Refs.FirstOrDefault(r => ReferenceEquals(r.Object, obj))?.Reference ?? HavokBehaviorSymbols.GetLabel(obj);
        }

        public object State(string node)
        {
            var obj = Node(node).Object;
            if (obj.GetType().Name is not ("StateInfo" or "hkbStateMachineStateInfo"))
                throw Error($"'{node}' is a {obj.GetType().Name}, not a state.");
            return obj;
        }

        public object MachineOf(object state)
        {
            return Symbols.GetParents(state).FirstOrDefault(p => p.GetType().Name == "hkbStateMachine")
                ?? throw Error($"{HavokBehaviorSymbols.GetLabel(state)} is not in a state machine.");
        }

        /// <summary>Runs an edit on the Behavior Editor's active view (one undo step), or fails with the reason</summary>
        public void Run(EditorAction action, string error)
        {
            if (action == null)
                throw Error(error ?? "The edit could not be made.");

            View.ActionManager.ExecuteAction(action);
        }

        public List<HavokScript> Scripts() => Havok.Scripts.ScriptsFor(Entry, Path);

        public HavokScript Script(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw Error("A script name is required. Use list_behavior_scripts to see them.");

            var scripts = Scripts();
            var wanted = name.Trim();

            return scripts.FirstOrDefault(s => string.Equals(s.Name, wanted, StringComparison.OrdinalIgnoreCase))
                ?? scripts.FirstOrDefault(s => string.Equals(System.IO.Path.GetFileNameWithoutExtension(s.Name), wanted, StringComparison.OrdinalIgnoreCase))
                ?? throw Error($"No script '{wanted}' is paired with this graph. Scripts: {string.Join(", ", scripts.Select(s => s.Name))}.");
        }
    }

    /// <summary>
    /// Runs an edit tool's body on the UI thread with the graph opened, returning its result as JSON
    /// </summary>
    private static Task<string> Edit(string binder, string file, CancellationToken cancellationToken, Func<Graph, object> body)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var g = Graph.Open(binder, file);
            var result = body(g);
            return ToJson(new { binder = g.Entry.Filename, file = g.Path, result });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    /// <summary>
    /// An event or variable index by name (name#n for the n-th of a repeated name, as DS3 has), or by number
    /// </summary>
    private static int RequireName(IList names, string name, string what)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error($"An {what} is required.");

        if (names == null)
            throw Error($"This graph has no {what} table.");

        var s = name.Trim();

        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
        {
            if (HavokBehaviorSymbols.GetName(names, index) == null)
                throw Error($"There is no {what} {index} (the table has {names.Count}).");
            return index;
        }

        var occurrence = 0;
        var hash = s.LastIndexOf('#');
        if (hash > 0 && int.TryParse(s[(hash + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
        {
            occurrence = n;
            s = s[..hash];
        }

        var found = HavokBehaviorSymbols.IndexOfName(names, s, occurrence);
        if (found < 0)
            throw Error($"There is no {what} named '{name.Trim()}'. Use get_behavior_names to see them.");

        return found;
    }

    private static int StateId(object machine, string toState)
    {
        if (string.IsNullOrWhiteSpace(toState))
            throw Error("toState is required (a state ID or name).");

        var states = HavokBehaviorSymbols.GetStates(machine);
        var s = toState.Trim();

        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
        {
            if (states.All(x => x.StateId != id))
                throw Error($"The state machine has no state with ID {id}.");
            return id;
        }

        var byName = states.Where(x => string.Equals(x.Name, s, StringComparison.OrdinalIgnoreCase)).ToList();
        if (byName.Count == 0)
            throw Error($"The state machine has no state named '{s}'.");

        return byName[0].StateId;
    }

    private static HavokPlacement RequirePlacement(Graph g, object obj, int placement)
    {
        var placements = HavokBehaviorOperations.FindPlacements(g.Symbols, obj);

        if (placements.Count == 0)
            throw Error($"{g.RefOf(obj)} isn't held anywhere it can be copied to.");

        if (placement < 0 || placement >= placements.Count)
            throw Error($"placement must be 0 to {placements.Count - 1}: " +
                        string.Join("; ", placements.Select((p, i) => $"{i}: {p.Description}")));

        var chosen = placements[placement];

        if (chosen.Kind is PlacementKind.Unsupported)
            throw Error($"It can't be copied there: {chosen.Description}" +
                        (placements.Count > 1 ? $" Other places: {string.Join("; ", placements.Select((p, i) => $"{i}: {p.Description}"))}" : ""));

        return chosen;
    }
    #endregion
}
