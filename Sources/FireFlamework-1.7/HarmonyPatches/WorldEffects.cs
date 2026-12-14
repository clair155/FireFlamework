using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using VEF.Things;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    // Large fires make rain more likely. Only count custom fires that rain can put out.
    [HarmonyPatch(typeof(FireWatcher), "UpdateObservations")]
    public static class FireWatcher_UpdateObservations_Patch
    {
        public static void Postfix(FireWatcher __instance)
        {
            List<CustomFireDef> defs = FF_Core.VanillaLikeFires;
            for (int i = 0; i < defs.Count; i++)
            {
                if (defs[i].rainExtinguishDamage <= 0.01f || defs[i].rainExtinguishDamageChance <= 0f)
                {
                    continue;
                }
                List<Thing> fires = __instance.map.listerThings.ThingsOfDef(defs[i]);
                for (int j = 0; j < fires.Count; j++)
                {
                    if (fires[j] is CustomFire fire)
                    {
                        __instance.fireDanger += FireWatcher.BaseDangerPerFire + fire.fireSize;
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(CompAbilityEffect_Waterskip), nameof(CompAbilityEffect_Waterskip.Apply), typeof(LocalTargetInfo), typeof(LocalTargetInfo))]
    public static class CompAbilityEffect_Waterskip_Apply_Patch
    {
        public static void Postfix(CompAbilityEffect_Waterskip __instance, LocalTargetInfo target)
        {
            Map map = __instance.parent.pawn.Map;
            if (!FireUtil.AnyVanillaLikeFireOn(map))
            {
                return;
            }
            foreach (IntVec3 c in __instance.AffectedCells(target, map))
            {
                List<Thing> things = c.GetThingList(map);
                for (int i = things.Count - 1; i >= 0; i--)
                {
                    if (things[i] is CustomFire fire && FF_Core.IsVanillaLike(fire) && fire.Def.canExtinguishInWater)
                    {
                        fire.Destroy();
                    }
                }
            }
        }
    }

    // Bomb explosions blow out vanilla fire.
    [HarmonyPatch(typeof(DamageWorker), "ExplosionDamageThing")]
    public static class DamageWorker_ExplosionDamageThing_Patch
    {
        public static void Postfix(DamageWorker __instance, Thing t, List<Thing> ignoredThings)
        {
            if (__instance.def == DamageDefOf.Bomb && FF_Core.IsVanillaLike(t) && !t.Destroyed && (ignoredThings == null || !ignoredThings.Contains(t)))
            {
                t.Destroy();
            }
        }
    }

    // A pawn that dies on fire leaves the fire at its corpse.
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
    public static class Pawn_Kill_Patch
    {
        public static void Prefix(Pawn __instance, out CustomFire __state)
        {
            __state = __instance.Spawned ? FireUtil.AttachedCustomFire(__instance) : null;
        }

        public static void Postfix(Pawn __instance, CustomFire __state)
        {
            if (__state != null && __instance.Dead && __instance.Corpse is Corpse { Spawned: true } corpse)
            {
                CustomFireUtility.TryStartCustomFireIn(corpse.Position, corpse.Map, __state.CurrentSize(), __state.instigator, __state.Def);
            }
        }
    }

    // Shooters do not pick a burning cell to stand in.
    [HarmonyPatch(typeof(CastPositionFinder), "CastPositionPreference")]
    public static class CastPositionFinder_CastPositionPreference_Patch
    {
        public static void Postfix(IntVec3 c, ref float __result)
        {
            if (__result >= 0f && FireUtil.StaticCustomFireAt(c, CastPositionFinder.req.caster.Map) != null)
            {
                __result = -1f;
            }
        }
    }
}
