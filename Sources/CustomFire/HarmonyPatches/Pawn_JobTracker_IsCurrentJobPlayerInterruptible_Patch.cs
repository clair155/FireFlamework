using HarmonyLib;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(Pawn_JobTracker), "IsCurrentJobPlayerInterruptible")]
    public static class Pawn_JobTracker_IsCurrentJobPlayerInterruptible_Patch
    {
        public static void Postfix(Pawn_JobTracker __instance, ref bool __result, Pawn ___pawn)
        {
            if (___pawn.HasAnyModFires(out _))
            {
                __result = false;
            }
        }
    }
}
