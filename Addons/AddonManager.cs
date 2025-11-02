using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Linq;
using AERengine.Core;

namespace AERengine.Addons;

/// <summary>
/// Manages loading and lifecycle of addons
/// </summary>
public class AddonManager
{
    private List<IAddon> _loadedAddons;
    private Engine _engine;

    public AddonManager(Engine engine)
    {
        _engine = engine;
        _loadedAddons = new List<IAddon>();
    }

    public void LoadAddons(string addonsPath)
    {
        Console.WriteLine($"Loading addons from: {addonsPath}");

        if (!Directory.Exists(addonsPath))
        {
            Console.WriteLine("Addons directory not found. Creating it...");
            Directory.CreateDirectory(addonsPath);
            return;
        }

        // Load all DLL files in the addons directory
        var dllFiles = Directory.GetFiles(addonsPath, "*.dll", SearchOption.AllDirectories);
        
        foreach (var dllFile in dllFiles)
        {
            try
            {
                LoadAddonFromAssembly(dllFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load addon from {dllFile}: {ex.Message}");
            }
        }

        // Also check for compiled addons in the current assembly
        LoadAddonsFromCurrentAssembly();

        Console.WriteLine($"Loaded {_loadedAddons.Count} addon(s)");
    }

    private void LoadAddonFromAssembly(string assemblyPath)
    {
        Assembly assembly = Assembly.LoadFrom(assemblyPath);
        LoadAddonsFromAssembly(assembly);
    }

    private void LoadAddonsFromCurrentAssembly()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        LoadAddonsFromAssembly(assembly);
    }

    private void LoadAddonsFromAssembly(Assembly assembly)
    {
        var addonTypes = assembly.GetTypes()
            .Where(t => typeof(IAddon).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var type in addonTypes)
        {
            try
            {
                IAddon? addon = Activator.CreateInstance(type) as IAddon;
                if (addon != null)
                {
                    addon.OnLoad(_engine);
                    _loadedAddons.Add(addon);
                    Console.WriteLine($"  Loaded addon: {addon.Name} v{addon.Version}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to instantiate addon {type.Name}: {ex.Message}");
            }
        }
    }

    public void UpdateAddons(float deltaTime)
    {
        foreach (var addon in _loadedAddons)
        {
            try
            {
                addon.OnUpdate(deltaTime);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating addon {addon.Name}: {ex.Message}");
            }
        }
    }

    public void UnloadAddons()
    {
        Console.WriteLine("Unloading addons...");
        foreach (var addon in _loadedAddons)
        {
            try
            {
                addon.OnUnload();
                Console.WriteLine($"  Unloaded addon: {addon.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error unloading addon {addon.Name}: {ex.Message}");
            }
        }
        _loadedAddons.Clear();
    }

    public IReadOnlyList<IAddon> GetLoadedAddons() => _loadedAddons.AsReadOnly();
}
