using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using VEF.Things;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    // VEF always throws the vanilla flecks. Swap them for the ones set in FireDefExtension.
    [HarmonyPatch]
    public static class CustomFire_Flecks_Patch
    {
        // Methods of FleckMaker. This class has one of the same name for each, with the fire as an extra argument.
        private static readonly string[] replacedMethods = { nameof(ThrowMicroSparks), nameof(ThrowSmoke), nameof(ThrowFireGlow) };

        public static bool Prepare()
        {
            return FF_Core.AnyCustomFlecks;
        }

        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(CustomFire), "TickInterval");
            yield return AccessTools.Method(typeof(CustomFire), "SpawnSmokeParticles");
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction code in instructions)
            {
                string replacement = replacedMethods.FirstOrDefault(name => code.Calls(AccessTools.Method(typeof(FleckMaker), name)));
                if (replacement == null)
                {
                    yield return code;
                    continue;
                }
                yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(code);
                yield return CodeInstruction.Call(typeof(CustomFire_Flecks_Patch), replacement);
            }
        }

        public static void ThrowSmoke(Vector3 loc, Map map, float size, CustomFire fire)
        {
            FleckDef fleck = SettingsOf(fire)?.SmokeFleckDef;
            if (fleck == null)
            {
                FleckMaker.ThrowSmoke(loc, map, size);
                return;
            }
            if (!loc.ShouldSpawnMotesAt(map))
            {
                return;
            }
            FleckCreationData data = FleckMaker.GetDataStatic(loc, map, fleck, Rand.Range(1.5f, 2.5f) * size);
            data.rotationRate = Rand.Range(-30f, 30f);
            data.velocityAngle = Rand.Range(30, 40);
            data.velocitySpeed = Rand.Range(0.5f, 0.7f);
            map.flecks.CreateFleck(data);
        }

        public static void ThrowMicroSparks(Vector3 loc, Map map, CustomFire fire)
        {
            FleckDef fleck = SettingsOf(fire)?.MicroSparksFleckDef;
            if (fleck == null)
            {
                FleckMaker.ThrowMicroSparks(loc, map);
                return;
            }
            if (!loc.ShouldSpawnMotesAt(map))
            {
                return;
            }
            loc += new Vector3(Rand.Value - 0.5f, 0f, Rand.Value - 0.5f);
            FleckCreationData data = FleckMaker.GetDataStatic(loc, map, fleck, Rand.Range(0.8f, 1.2f));
            data.rotationRate = Rand.Range(-12f, 12f);
            data.velocityAngle = Rand.Range(35, 45);
            data.velocitySpeed = 1.2f;
            map.flecks.CreateFleck(data);
        }

        public static void ThrowFireGlow(Vector3 loc, Map map, float size, CustomFire fire)
        {
            FleckDef fleck = SettingsOf(fire)?.FireGlowFleckDef;
            if (fleck == null)
            {
                FleckMaker.ThrowFireGlow(loc, map, size);
                return;
            }
            if (!loc.ShouldSpawnMotesAt(map))
            {
                return;
            }
            loc += size * new Vector3(Rand.Value - 0.5f, 0f, Rand.Value - 0.5f);
            if (!loc.InBounds(map))
            {
                return;
            }
            FleckCreationData data = FleckMaker.GetDataStatic(loc, map, fleck, Rand.Range(4f, 6f) * size);
            data.rotationRate = Rand.Range(-3f, 3f);
            data.velocityAngle = Rand.Range(0, 360);
            data.velocitySpeed = 0.12f;
            map.flecks.CreateFleck(data);
        }

        private static FireDefExtension SettingsOf(CustomFire fire) => fire.def.GetModExtension<FireDefExtension>();
    }

    // Custom icon for fires with FireIconPath. Other custom fires use the vanilla burning icon.
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawIcons")]
    public static class ColonistBarColonistDrawer_DrawIcons_Patch
    {
        public static bool Prepare()
        {
            return FF_Core.FireIcons.Count > 0;
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return VanillaBurningCheck.Replace(instructions, typeof(ColonistBarColonistDrawer_DrawIcons_Patch), nameof(ShowVanillaIcon));
        }

        public static bool ShowVanillaIcon(Thing colonist)
        {
            // Not AttachedCustomFire: the icon also works for fires with TreatAsVanillaFire off.
            CustomFire fire = colonist.Spawned ? FireUtil.FindAttachedCustomFire(colonist, f => FF_Core.FireIcons.ContainsKey(f.def)) : null;
            if (fire == null)
            {
                return colonist.IsBurning();
            }
            string adjective = fire.def.GetModExtension<FireDefExtension>().FireAdjective ?? fire.def.label;
            ColonistBarColonistDrawer.tmpIconsToDraw.Add(new ColonistBarColonistDrawer.IconDrawCall(
                FF_Core.FireIcons[fire.def], "ActivityIconAnyBurning".Translate(adjective).CapitalizeFirst()));
            return FireUtil.IsBurningVanilla(colonist);
        }
    }
}
