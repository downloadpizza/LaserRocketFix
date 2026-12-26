using HarmonyLib;
using UnityEngine;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;

internal class Patch
{
    [HarmonyPatch(typeof(WeaponManager), "SalvoFire")]
    internal static class SalvoFirePatch
    {
        static bool Prefix(WeaponManager __instance, List<Unit> targets, float salvoInterval, ref UniTask __result)
        {
            __result = SalvoFireModified(__instance, targets, salvoInterval);
            return false;
        }

        static async UniTask SalvoFireModified(WeaponManager __instance, List<Unit> targets, float salvoInterval)
        {
            int i = 0;
            WeaponStation salvoStation = __instance.currentWeaponStation;
            CancellationToken cancel = __instance.destroyCancellationToken;
            Aircraft selfAircraft = Traverse.Create(__instance).Field<Aircraft>("aircraft").Value;
            while (i < targets.Count)
            {
                Unit unit = targets[i];
                if (unit != null && !unit.disabled)
                {
                    if (!salvoStation.WeaponInfo.laserGuided || (selfAircraft.NetworkHQ != null && selfAircraft.NetworkHQ.IsTargetLased(unit)))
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
