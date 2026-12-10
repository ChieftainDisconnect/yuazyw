// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using Dalamud.Plugin;
using System.Runtime.Loader;

namespace ECommons.Reflection;
internal class CachedPluginEntry
{
    internal object Plugin;
    internal AssemblyLoadContext Context;

    internal CachedPluginEntry(object plugin, AssemblyLoadContext context)
    {
        Plugin = plugin;
        Context = context;
    }
}
