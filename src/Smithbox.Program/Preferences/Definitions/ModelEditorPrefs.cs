using Hexa.NET.ImGui;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Preferences;

public class ModelEditorPrefs
{
    public static Type GetPrefType()
    {
        return typeof(ModelEditorPrefs);
    }

    // The Model Editor's only setting so far, Community Names, is the toggle in its Properties window
}
