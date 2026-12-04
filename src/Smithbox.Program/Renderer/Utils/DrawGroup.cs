using System.Collections.Generic;

namespace StudioCore.Renderer;

public class DrawGroup
{
    public DrawGroup()
    {
        AlwaysVisible = true;
    }

    public DrawGroup(uint[] groups)
    {
        AlwaysVisible = false;
        RenderGroups = groups;
    }

    public bool AlwaysVisible { get; set; } = true;
    public uint[] RenderGroups { get; set; }

    /// <summary>
    /// On an object's groups: what it belongs to (its map), for <see cref="ScopeOverrides" />. Null for none.
    /// </summary>
    public object Scope { get; set; }

    /// <summary>
    /// On an object's groups: no groups means never drawn, instead of always drawn (ER's loader states other than the
    /// default, where the game leaves zero groups as they are).
    /// </summary>
    public bool ZeroGroupsHidden { get; set; }

    /// <summary>
    /// On a scene's display groups: other display groups for objects of a scope, such as a connect collision's groups
    /// for its target map (Display Groups tool, View From Connect). Null when nothing is overridden.
    /// </summary>
    public Dictionary<object, DrawGroup> ScopeOverrides { get; set; }

    /// <summary>
    /// On an object's groups: tested against a scope override's <see cref="CharacterGroups" /> when it has them (a
    /// character: DS1R draws characters by the draw mask, map pieces and objects by the wider back mask).
    /// </summary>
    public bool IsCharacter { get; set; }

    /// <summary>
    /// On a scope override: the mask characters are tested against, when it differs from <see cref="RenderGroups" />
    /// (DS1R: RenderGroups is the block's back mask, these its draw mask). Null when characters use RenderGroups.
    /// </summary>
    public uint[] CharacterGroups { get; set; }

    /// <summary>
    /// On a scope override: when its draw mask (<see cref="CharacterGroups" />, else <see cref="RenderGroups" />) is
    /// empty, nothing of the scope is drawn, zero-group objects included (DS1R switches a whole block off).
    /// </summary>
    public bool HidesAllWhenEmpty { get; set; }

    /// <summary>The mask an object's groups are tested against in this display group</summary>
    public uint[] MaskFor(bool isCharacter) => isCharacter && CharacterGroups != null ? CharacterGroups : RenderGroups;

    /// <summary>Whether this display group (a scope override) switches its whole scope off</summary>
    public bool IsSwitchedOff
    {
        get
        {
            if (!HidesAllWhenEmpty)
                return false;

            var mask = CharacterGroups ?? RenderGroups;
            if (mask == null)
                return false;

            foreach (var w in mask)
            {
                if (w != 0)
                    return false;
            }

            return true;
        }
    }

    public bool IsInDisplayGroup(DrawGroup disp)
    {
        if (Scope != null && disp?.ScopeOverrides != null && disp.ScopeOverrides.TryGetValue(Scope, out var scoped))
        {
            disp = scoped;
        }

        if (AlwaysVisible || disp.AlwaysVisible || RenderGroups == null)
        {
            return true;
        }

        if (disp.IsSwitchedOff)
        {
            return false;
        }

        var mask = disp.MaskFor(IsCharacter);
        var isAllZero = true;

        for (var i = 0; i < RenderGroups.Length && i < mask.Length; i++)
        {
            if ((RenderGroups[i] & mask[i]) != 0)
            {
                return true;
            }

            if (RenderGroups[i] != 0)
            {
                isAllZero = false;
            }
        }

        if (isAllZero)
        {
            return !ZeroGroupsHidden;
        }

        return false;
    }
}
