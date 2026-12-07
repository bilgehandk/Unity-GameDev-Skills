using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Saves and loads Input System binding overrides as JSON in persistentDataPath.
/// Call <see cref="Load"/> at boot before gameplay reads input, and <see cref="Save"/> after every rebind or reset.
/// Check SaveBindingOverridesAsJson / LoadBindingOverridesFromJson in the docs for your Input System version.
/// </summary>
public static class BindingOverrides
{
    const string FileName = "bindings.json";
    static string PathOnDisk => Path.Combine(Application.persistentDataPath, FileName);

    public static void Save(InputActionAsset asset)
    {
        string tmp = PathOnDisk + ".tmp";
        File.WriteAllText(tmp, asset.SaveBindingOverridesAsJson());
        if (File.Exists(PathOnDisk)) File.Replace(tmp, PathOnDisk, null);
        else File.Move(tmp, PathOnDisk);
    }

    /// <summary>Applies saved overrides. A file that no longer matches the actions is deleted and defaults are kept.</summary>
    public static void Load(InputActionAsset asset)
    {
        if (!File.Exists(PathOnDisk)) return;
        try
        {
            asset.LoadBindingOverridesFromJson(File.ReadAllText(PathOnDisk));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Saved bindings don't match the actions, using defaults: {e.Message}");
            asset.RemoveAllBindingOverrides();
            File.Delete(PathOnDisk);
        }
    }

    public static void ResetAll(InputActionAsset asset)
    {
        asset.RemoveAllBindingOverrides();
        Save(asset);
    }
}
