using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

// ReSharper disable UnusedParameter.Global
// ReSharper disable once UnusedMember.Global
namespace LargeUIScale;

public static class Patcher
{
    private static Harmony _harmony;

    public static int Initialize(nint arg, int sizeBytes)
    {
        try
        {
            Console.WriteLine("========================================");
            Console.WriteLine("[LargeUIScale] Initializing ui scale patch...");
            Console.WriteLine("========================================");
            ApplyHarmonyPatches();
            Console.WriteLine("[LargeUIScale] Patch initialized successfully");
            Console.WriteLine("========================================");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[LargeUIScale] ERROR: " + ex.Message);
            Console.WriteLine("[LargeUIScale] Stack: " + ex.StackTrace);
            return -1;
        }
    }

    private static void ApplyHarmonyPatches()
    {
        try
        {
            _harmony = new Harmony("ink.terraria.LargeUIScale");
            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "tModLoader");
            if (assembly != null)
            {
                ApplyPatchesInternal(assembly);
            }
            else
            {
                AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoaded;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[LargeUIScale] Failed to apply Harmony patches: " + ex.Message);
            throw;
        }
    }

    private static void OnAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
    {
        try
        {
            if (args.LoadedAssembly.GetName().Name != "tModLoader") return;
            ApplyPatchesInternal(args.LoadedAssembly);
            AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoaded;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[LargeUIScale] Error in OnAssemblyLoaded: " + ex.Message);
            Console.WriteLine("[LargeUIScale] Stack: " + ex.StackTrace);
        }
    }

    private static Assembly _assembly;

    private static void ApplyPatchesInternal(Assembly assembly)
    {
        _assembly = assembly;
        
        var loadConfigMethod =
            assembly.GetType("Terraria.Main")!
                .GetMethod("LoadSettings",
                    BindingFlags.Instance | BindingFlags.NonPublic)!;
        
        _harmony.Patch(
            original: loadConfigMethod,
            postfix: new HarmonyMethod(typeof(Patcher).GetMethod("OnConfigLoaded",
                BindingFlags.NonPublic | BindingFlags.Static))
        );
        
        var getMethod = _assembly.GetType("Terraria.Main")!
            .GetProperty("UIScaleMax",
                BindingFlags.Instance | BindingFlags.Public)!
            .GetMethod!;
        _harmony.Patch(
            original: getMethod ,
            prefix: new HarmonyMethod(typeof(Patcher).GetMethod("UiScaleMaxPrefix",
                BindingFlags.NonPublic | BindingFlags.Static))
        );
    }
    
    // ReSharper disable once UnusedMember.Local
    // ReSharper disable once InconsistentNaming
    // ReSharper disable once RedundantAssignment
    private static bool UiScaleMaxPrefix(ref float __result)
    {
        __result = 999f;
        return false;
    }

    // ReSharper disable once UnusedMember.Local
    private static void OnConfigLoaded()
    {
        
        var setMethod = _assembly.GetType("Terraria.Main")!
                .GetProperty("UIScale",
                    BindingFlags.Static | BindingFlags.Public)!
                .SetMethod!;
        
        setMethod.Invoke(null, [2.8f]);
        
        
    }
    
}