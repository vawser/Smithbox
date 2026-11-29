using Hexa.NET.ImGui;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Preferences;

public class MaterialEditorPrefs
{
    public static Type GetPrefType()
    {
        return typeof(MaterialEditorPrefs);
    }

    // The Material Editor's only setting so far, Community Names, is the book toggle in its Properties window
}
