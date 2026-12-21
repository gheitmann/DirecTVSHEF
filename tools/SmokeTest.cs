using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
[assembly: System.Reflection.AssemblyVersion("1.39.0.0")]
internal static class SmokeTest
{
    private static string _tvDir;
    private static Assembly Resolve(object sender, ResolveEventArgs args)
    {
        string name = new AssemblyName(args.Name).Name;
        foreach (string dir in new[] { _tvDir, Path.Combine(_tvDir, "Plugins") })
        {
            foreach (string ext in new[] { ".dll", ".exe" })
            {
                string p = Path.Combine(dir, name + ext);
                if (File.Exists(p)) return Assembly.LoadFrom(p);
            }
        }
        return null;
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string dll = args.Length > 0 ? args[0] : @"bin\Release\DirecTV_SHEF.dll";
        _tvDir = args.Length > 1 ? args[1] : @"C:\Program Files\Team MediaPortal\MediaPortal TV Server";
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        Assembly asm = Assembly.LoadFrom(Path.GetFullPath(dll));
        Console.WriteLine("Assembly: " + asm.FullName);
        Console.WriteLine("Runtime: " + asm.ImageRuntimeVersion);
        foreach (CustomAttributeData a in asm.GetCustomAttributesData())
        {
            if (a.AttributeType.Name == "CompatibleVersionAttribute" || a.AttributeType.Name == "TargetFrameworkAttribute")
                Console.WriteLine("  " + a.AttributeType.FullName + "(" + string.Join(", ", a.ConstructorArguments.Select(c => c.Value)) + ")");
        }
        foreach (AssemblyName r in asm.GetReferencedAssemblies()) Console.WriteLine("  " + r.Name + " " + r.Version);
        Type pluginType = asm.GetExportedTypes().FirstOrDefault(t => t.IsClass && !t.IsAbstract &&
            t.FindInterfaces((m, c) => m.ToString() == (string)c, "TvEngine.ITvServerPlugin").Length > 0);
        if (pluginType == null) { Console.WriteLine("FAIL: no ITvServerPlugin implementation found"); return 1; }
        Console.WriteLine("Plugin type: " + pluginType.FullName);
        object plugin = Activator.CreateInstance(pluginType);
        Console.WriteLine("Plugin: " + pluginType.GetProperty("Name").GetValue(plugin, null)
            + " | Author=" + pluginType.GetProperty("Author").GetValue(plugin, null)
            + " | Version=" + pluginType.GetProperty("Version").GetValue(plugin, null)
            + " | MasterOnly=" + pluginType.GetProperty("MasterOnly").GetValue(plugin, null));
        try
        {
            Type cm = Assembly.Load("Common.Utils").GetType("MediaPortal.Common.Utils.CompatibilityManager");
            try { cm.GetMethod("CheckLoadedAssemblies", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance).Invoke(null, null); } catch { }
            object current = cm.GetMethod("GetCurrentVersion").Invoke(null, null);
            object ok = cm.GetMethod("IsPluginCompatible", new[] { typeof(Type) }).Invoke(null, new object[] { pluginType });
            Console.WriteLine("CompatibilityManager current version: " + current + " | IsPluginCompatible(pluginType)=" + ok);
        }
        catch (Exception ex) { Console.WriteLine("CompatibilityManager check skipped: " + (ex.InnerException ?? ex).Message); }
        object setup = pluginType.GetProperty("Setup").GetValue(plugin, null);
        Console.WriteLine("Setup: " + setup.GetType().FullName + " base=" + setup.GetType().BaseType.FullName);
        var tabs = ((UserControl)setup).Controls.OfType<TabControl>().FirstOrDefault();
        Console.WriteLine("Tabs: " + (tabs == null ? "<none>" : string.Join(", ", tabs.TabPages.Cast<TabPage>().Select(t => t.Text))));
        ((UserControl)setup).Dispose();
        Console.WriteLine("OK");
        return 0;
    }
}
