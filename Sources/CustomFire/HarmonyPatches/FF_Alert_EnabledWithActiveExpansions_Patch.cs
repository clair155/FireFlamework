using HarmonyLib;
using RimWorld;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(Alert), "EnabledWithActiveExpansions", MethodType.Getter)]
    public static class FF_Alert_EnabledWithActiveExpansions_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(Alert __instance)
        {
            if (__instance is Alert_FireInHomeArea)
            {
                return false;
            }
            return true;
        }
    }
}
