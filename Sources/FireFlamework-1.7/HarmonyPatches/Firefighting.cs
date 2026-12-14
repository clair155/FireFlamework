using HarmonyLib;
using RimWorld;
using VEF.Things;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace FireFlamework.HarmonyPatches
{
    // VEF covers colonists (work giver). These two cover raiders building a siege camp and dryads.

    [HarmonyPatch(typeof(JobGiver_FightFiresNearPoint), "TryGiveJob")]
    public static class JobGiver_FightFiresNearPoint_Patch
    {
        public static void Postfix(JobGiver_FightFiresNearPoint __instance, Pawn pawn, ref Job __result)
        {
            if (__result == null)
            {
                __result = Firefighting.BeatClosestFireJob(pawn, pawn.GetLord().CurLordToil.FlagLoc, __instance.maxDistFromPoint);
            }
        }
    }

    [HarmonyPatch(typeof(JobGiver_FightFiresNearConnectedTree), "TryGiveJob")]
    public static class JobGiver_FightFiresNearConnectedTree_Patch
    {
        public static void Postfix(Pawn pawn, ref Job __result)
        {
            if (__result != null || !FireUtil.AnyVanillaLikeFireOn(pawn.Map))
            {
                return;
            }
            foreach (Thing tree in pawn.connections.ConnectedThings)
            {
                // Like vanilla, only look at the first tree that can be reached.
                if (tree.Spawned && tree.Map == pawn.Map && pawn.CanReach(tree, PathEndMode.Touch, Danger.Deadly))
                {
                    __result = Firefighting.BeatClosestFireJob(pawn, tree.Position, JobGiver_FightFiresNearConnectedTree.FightFireDistance);
                    return;
                }
            }
        }
    }

    public static class Firefighting
    {
        public static Job BeatClosestFireJob(Pawn pawn, IntVec3 center, float maxDistance)
        {
            Thing closest = null;
            foreach (CustomFireDef def in FF_Core.VanillaLikeFires)
            {
                if (!def.useDefaultWorkGiver || pawn.Map.listerThings.ThingsOfDef(def).Count == 0)
                {
                    continue;
                }
                Thing fire = GenClosest.ClosestThingReachable(center, pawn.Map, ThingRequest.ForDef(def), PathEndMode.Touch,
                    TraverseParms.For(pawn), maxDistance, JobGiver_FightFiresNearPoint.FireValidator(pawn));
                if (fire != null && (closest == null || center.DistanceToSquared(fire.Position) < center.DistanceToSquared(closest.Position)))
                {
                    closest = fire;
                }
            }
            return closest == null ? null : JobMaker.MakeJob(((CustomFireDef)closest.def).beatFireJobDef, closest);
        }
    }
}
