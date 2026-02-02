using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(JobGiver_FightFiresNearConnectedTree), "TryGiveJob")]
    public static class FF_JobGiver_FightFiresNearConnectedTree_TryGiveJob_Patch
    {
        private static bool Prefix(JobGiver_FightFiresNearConnectedTree __instance, Pawn pawn, ref Job __result)
        {
            Thing thing = pawn.connections.ConnectedThings.FirstOrDefault((Thing x) => x.Spawned && x.Map == pawn.Map && pawn.CanReach(x, PathEndMode.Touch, Danger.Deadly));
            if (thing == null)
            {
                return true;
            }
            foreach (ThingDef fireDef in FF_Core.AllModFireThings)
            {
                Thing thing1 = GenClosest.ClosestThingReachable(thing.Position, pawn.Map, ThingRequest.ForDef(fireDef), PathEndMode.Touch, TraverseParms.For(pawn), 10f, UtilityForFires.ModFireValidator(pawn));
                if (thing1 != null)
                {
                    __result = JobMaker.MakeJob(FF_DefOf.BeatModFire, thing1);
                    return false;
                }
            }
            return true;
        }
    }
}
