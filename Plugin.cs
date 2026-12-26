using BepInEx;
using HarmonyLib;
using System.Reflection;

public static class PluginInfo
{
    public const string PLUGIN_GUID = "at.downloadpizza.laserrocketfix";
    public const string PLUGIN_NAME = "LaserRocketFix";
    public const string PLUGIN_VERSION = "0.0.3";
}

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static BepInEx.Logging.ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll();
        MethodBase salvo = AccessTools.Method(typeof(WeaponManager), "SalvoFire");
        MethodBase fire = AccessTools.Method(typeof(WeaponManager), "Fire");
        Log.LogInfo($"LaserRocketFix Drift Fix loaded. patch: SalvoFire={(salvo != null && Harmony.GetPatchInfo(salvo) != null)} Fire={(fire != null && Harmony.GetPatchInfo(fire) != null)}");
    }
}

