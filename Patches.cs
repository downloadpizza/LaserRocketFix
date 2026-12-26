using HarmonyLib;
using UnityEngine;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;

internal class Patch
{
    static Aircraft GetAircraft(WeaponManager wm) => Traverse.Create(wm).Field<Aircraft>("aircraft").Value;
    static List<Unit> GetTargets(WeaponManager wm) => Traverse.Create(wm).Field<List<Unit>>("targetList").Value;

    [HarmonyPatch(typeof(WeaponManager), "Fire")]
    internal static class FirePatch
    {
        static bool Prefix(WeaponManager __instance)
        {
            WeaponStation station = __instance.currentWeaponStation;
            if (station == null || station.WeaponInfo == null || !station.WeaponInfo.laserGuided)
                return true;
            List<Unit> targets = GetTargets(__instance);
            if (targets == null || targets.Count != 1 || targets[0] == null)
                return true;
            Aircraft aircraft = GetAircraft(__instance);
            bool lased = aircraft.NetworkHQ != null && aircraft.NetworkHQ.IsTargetLased(targets[0]);
            Plugin.Log.LogInfo($"LaserRocketFix: single-target Fire target={targets[0].unitName} lased={lased}");
            return lased;
        }
    }

    [HarmonyPatch(typeof(WeaponManager), "SalvoFire")]
    internal static class SalvoFirePatch
    {
        static bool Prefix(WeaponManager __instance, List<Unit> targets, float salvoInterval, ref UniTask __result)
        {
            WeaponStation station = __instance.currentWeaponStation;
            Aircraft aircraft = GetAircraft(__instance);
            bool laser = station != null && station.WeaponInfo != null && station.WeaponInfo.laserGuided;
            int lased = 0;
            if (targets != null)
                foreach (Unit t in targets)
                    if (t != null && aircraft.NetworkHQ != null && aircraft.NetworkHQ.IsTargetLased(t))
                        lased++;
            Plugin.Log.LogInfo($"LaserRocketFix: SalvoFire n={(targets != null ? targets.Count : 0)} laser={laser} hq={(aircraft.NetworkHQ != null)} lased={lased}");
            __result = SalvoFireModified(__instance, targets, salvoInterval);
            return false;
        }

        static async UniTask SalvoFireModified(WeaponManager __instance, List<Unit> targets, float salvoInterval)
        {
            int i = 0;
            WeaponStation salvoStation = __instance.currentWeaponStation;
            CancellationToken cancel = __instance.destroyCancellationToken;
            Aircraft selfAircraft = GetAircraft(__instance);
            while (i < targets.Count)
            {
                Unit unit = targets[i];
                if (unit != null && !unit.disabled)
                {
                    bool lased = selfAircraft.NetworkHQ != null && selfAircraft.NetworkHQ.IsTargetLased(unit);
                    bool launch = !salvoStation.WeaponInfo.laserGuided || lased;
                    Plugin.Log.LogInfo($"LaserRocketFix: salvo target={unit.unitName} lased={lased} launch={launch}");
                    if (launch)
                    {
                        salvoStation.LaunchMount(selfAircraft, targets[i], default(GlobalPosition));
                    }
                }
                i++;
                await UniTask.Delay((int)(salvoInterval * 1000f));
                if (cancel.IsCancellationRequested)
                {
                    return;
                }
                if (selfAircraft.disabled)
                {
                    break;
                }
            }
            salvoStation.SalvoInProgress = false;
        }
    }
}
