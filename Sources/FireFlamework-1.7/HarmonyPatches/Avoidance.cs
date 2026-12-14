using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using VEF.Things;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    // Same extra path cost as vanilla fire: 1000 in the cell, 150 next to it.
    [HarmonyPatch(typeof(PathGrid), nameof(PathGrid.CalculatedCostAt))]
    public static class PathGrid_CalculatedCostAt_Patch
    {
        public static void Postfix(PathGrid __instance, IntVec3 c, bool perceivedStatic, ref int __result)
        {
            if (!perceivedStatic || __result >= PathGrid.ImpassableCost)
            {
                return;
            }
            Map map = __instance.map;
            for (int i = 0; i < 9; i++)
            {
                IntVec3 offset = GenAdj.AdjacentCellsAndInside[i];
                IntVec3 cell = c + offset;
                // Vanilla already added the cost for cells that also have a vanilla fire.
                if (cell.InBounds(map) && FireUtil.StaticCustomFireAt(cell, map) != null && !FireUtil.HasStaticVanillaFire(cell, map))
                {
                    __result += offset.x != 0 || offset.z != 0 ? 150 : 1000;
                }
            }
        }
    }

    // Vanilla only counts vanilla fires. Count both kinds together when a custom fire is on the map.
    [HarmonyPatch(typeof(FleeUtility), nameof(FleeUtility.FleeLargeFireJob))]
    public static class FleeUtility_FleeLargeFireJob_Patch
    {
        public static void Postfix(Pawn pawn, int minFiresNearbyToFlee, int distToFireToFlee, int fleeDistance, ref Job __result)
        {
            if (__result != null || !FireUtil.AnyVanillaLikeFireOn(pawn.Map))
            {
                return;
            }
            List<CustomFireDef> defs = FF_Core.VanillaLikeFires;
            int total = pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Fire).Count;
            for (int i = 0; i < defs.Count; i++)
            {
                total += pawn.Map.listerThings.ThingsOfDef(defs[i]).Count;
            }
            if (total < minFiresNearbyToFlee)
            {
                return;
            }

            TraverseParms traverseParms = TraverseParms.For(pawn);
            float maxDistSq = FleeUtility.MinFiresNearbyRadius * FleeUtility.MinFiresNearbyRadius;
            float fleeDistSq = distToFireToFlee * distToFireToFlee;
            Thing closestFire = null;
            float closestDistSq = float.MaxValue;
            int firesCount = 0;

            void Count(List<Thing> fires)
            {
                for (int i = 0; i < fires.Count; i++)
                {
                    float distSq = pawn.Position.DistanceToSquared(fires[i].Position);
                    if (distSq > maxDistSq)
                    {
                        continue;
                    }
                    if (distSq < closestDistSq)
                    {
                        closestDistSq = distSq;
                        closestFire = fires[i];
                    }
                    firesCount++;
                }
            }

            bool ShouldFlee() => closestFire != null && closestDistSq <= fleeDistSq && firesCount >= minFiresNearbyToFlee;

            RegionTraverser.BreadthFirstTraverse(pawn.Position, pawn.Map, (Region from, Region to) => to.Allows(traverseParms, isDestination: false), (Region region) =>
            {
                Count(region.ListerThings.ThingsInGroup(ThingRequestGroup.Fire));
                for (int i = 0; i < defs.Count; i++)
                {
                    Count(region.ListerThings.ThingsOfDef(defs[i]));
                }
                return ShouldFlee();
            }, FleeUtility.MinFiresNearbyRegionsToScan);

            if (ShouldFlee())
            {
                __result = FleeUtility.FleeJob(pawn, closestFire, fleeDistance);
            }
        }
    }
}
