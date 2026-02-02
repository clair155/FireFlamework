using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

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
