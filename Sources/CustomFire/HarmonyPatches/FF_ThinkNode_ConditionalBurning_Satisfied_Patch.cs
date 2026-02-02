using HarmonyLib;
using RimWorld;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(ThinkNode_ConditionalBurning), "Satisfied")]
    public static class FF_ThinkNode_ConditionalBurning_Satisfied_Patch
    {
        private static bool Prefix(Pawn pawn, ref bool __result)
        {
            if (pawn.IsBurning())
            {
                __result = true;
                return false;
            }
            return true;
        }
    }
}
