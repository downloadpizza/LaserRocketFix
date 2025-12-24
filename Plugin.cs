using BepInEx;
using HarmonyLib;

public static class PluginInfo
{
    public const string PLUGIN_GUID = "at.downloadpizza.laserrocketfix";
    public const string PLUGIN_NAME = "LaserRocketFix";
    public const string PLUGIN_VERSION = "0.0.1";
}

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll();
        Logger.LogInfo("LaserRocketFix Drift Fix loaded.");
    }
}

