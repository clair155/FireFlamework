using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(JobGiver_FightFiresNearPoint), "TryGiveJob")]
    public static class FF_JobGiver_FightFiresNearPoint_TryGiveJob_Patch
    {
        private static bool Prefix(JobGiver_FightFiresNearPoint __instance, Pawn pawn, ref Job __result)
        {
            foreach (ThingDef fireDef in FF_Core.AllModFireThings)
            {
                Thing thing = GenClosest.ClosestThingReachable(pawn.GetLord().CurLordToil.FlagLoc, pawn.Map, ThingRequest.ForDef(fireDef), PathEndMode.Touch, TraverseParms.For(pawn), __instance.maxDistFromPoint, UtilityForFires.ModFireValidator(pawn));
                if (thing != null)
                {
                    __result = JobMaker.MakeJob(FF_DefOf.BeatModFire, thing);
                    return false;
                }
            }
            return true;
        }
    }
}
