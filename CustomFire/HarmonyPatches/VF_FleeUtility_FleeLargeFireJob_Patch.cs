using System.Collections.Generic;
using FireFlamework;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(FleeUtility), "FleeLargeFireJob")]
    public static class VF_FleeUtility_FleeLargeFireJob_Patch
    {
        [HarmonyPrefix]
        public static bool FleeLargeModFireJob(Pawn pawn, int minFiresNearbyToFlee, int distToFireToFlee, int fleeDistance, ref Job __result)
        {
            if(FF_Core.AllModFireThings.NullOrEmpty())
            {
                return true;
            }

            foreach (ThingDef fireDef in FF_Core.AllModFireThings)
            {
                if (pawn.Map.listerThings.ThingsOfDef(fireDef).Count < minFiresNearbyToFlee)
                {
                    return true;
                }
            }

            TraverseParms tp = TraverseParms.For(pawn);
            Thing closestFire = null;
            float closestDistSq = -1f;
            int firesCount = 0;
            RegionTraverser.BreadthFirstTraverse(pawn.Position, pawn.Map, (Region from, Region to) => to.Allows(tp, isDestination: false), delegate (Region x)
            {
                foreach (ThingDef closestFireDef in FF_Core.AllModFireThings)
                {
                    List<Thing> list = x.ListerThings.ThingsOfDef(closestFireDef);
                    for (int i = 0; i < list.Count; i++)
                    {
                        float num = pawn.Position.DistanceToSquared(list[i].Position);
                        if (!(num > (float)(FleeUtility.MinFiresNearbyRadius * FleeUtility.MinFiresNearbyRadius)))
                        {
                            if (closestFire == null || num < closestDistSq)
                            {
                                closestDistSq = num;
                                closestFire = list[i];
                            }
                            firesCount++;
                        }
                    }
                    return closestDistSq <= (float)(distToFireToFlee * distToFireToFlee) && firesCount >= minFiresNearbyToFlee;
                }
                return false;
            }, FleeUtility.MinFiresNearbyRegionsToScan);
            if (closestDistSq <= (float)(distToFireToFlee * distToFireToFlee) && firesCount >= minFiresNearbyToFlee)
            {
                Job job = FleeUtility.FleeJob(pawn, closestFire, fleeDistance);
                if (job != null)
                {
                    __result = job;
                    return false;
                }
            }
            return true;
        }
    }
}
