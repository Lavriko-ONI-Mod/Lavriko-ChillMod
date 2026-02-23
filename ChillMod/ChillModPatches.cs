using HarmonyLib;
using UnityEngine;

namespace Lavriko.ChillMod
{
    [HarmonyPatch(typeof(MinionIdentity), "OnSpawn")]
    public static class MinionIdentity_OnSpawn_Patch
    {
        public static void Postfix(MinionIdentity __instance)
        {
            if (__instance.gameObject.GetComponent<StressMonitor>() == null)
            {
                __instance.gameObject.AddComponent<StressMonitor>();
            }
        }
    }

    public class ChillModPatches : KMod.UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Debug.Log("ChillMod loaded: Dupes will be monitored for stress.");
        }
    }
}
