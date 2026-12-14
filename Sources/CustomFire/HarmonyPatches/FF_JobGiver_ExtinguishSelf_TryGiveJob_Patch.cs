using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(JobGiver_ExtinguishSelf), "TryGiveJob")]
    public static class FF_JobGiver_ExtinguishSelf_TryGiveJob_Patch
    {
        private static bool Prefix(JobGiver_ExtinguishSelf __instance, Pawn pawn, ref Job __result)
        {
            if (pawn.HasAnyModFires(out FireFrame fire) && fire.CanBeExtinguished() && Rand.Value < 0.1f)
            {
                __result = JobMaker.MakeJob(FF_DefOf.ExtinguishModSelf, fire);
                return false;
            }
            return true;
        }
    }
}
