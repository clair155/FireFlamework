using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using VEF.Things;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    // Also covers IsBurning for cells and for everything that is not a pawn.
    [HarmonyPatch(typeof(FireUtility), nameof(FireUtility.ContainsStaticFire))]
    public static class FireUtility_ContainsStaticFire_Patch
    {
        public static void Postfix(IntVec3 c, Map map, ref bool __result)
        {
            if (!__result)
            {
                __result = FireUtil.StaticCustomFireAt(c, map) != null;
            }
        }
    }

    [HarmonyPatch(typeof(FireUtility), nameof(FireUtility.IsBurning), typeof(Thing))]
    public static class FireUtility_IsBurning_Patch
    {
        public static void Postfix(Thing t, ref bool __result)
        {
            if (!__result && t is Pawn && t.Spawned && !t.Destroyed)
            {
                __result = FireUtil.AttachedCustomFire(t) != null;
            }
        }
    }

    // A pawn already on a custom fire does not catch vanilla fire as well. VEF checks the other way around.
    [HarmonyPatch(typeof(FireUtility), nameof(FireUtility.ChanceToAttachFireCumulative))]
    public static class FireUtility_ChanceToAttachFireCumulative_Patch
    {
        public static void Postfix(Thing t, ref float __result)
        {
            if (__result > 0f && FireUtil.AttachedCustomFire(t) != null)
            {
                __result = 0f;
            }
        }
    }

    [HarmonyPatch(typeof(FireUtility), nameof(FireUtility.TryAttachFire))]
    public static class FireUtility_TryAttachFire_Patch
    {
        public static bool Prefix(Thing t)
        {
            return FireUtil.AttachedCustomFire(t) == null;
        }
    }

    [HarmonyPatch(typeof(FireUtility), nameof(FireUtility.ChanceToStartFireIn))]
    public static class FireUtility_ChanceToStartFireIn_Patch
    {
        public static void Postfix(IntVec3 c, Map map, ref float __result)
        {
            if (__result > 0f && FireUtil.StaticCustomFireAt(c, map) != null)
            {
                __result = 0f;
            }
        }
    }

    // VEF only checks for the same custom fire, so two kinds of fire could burn in one cell.
    [HarmonyPatch(typeof(CustomFireUtility), nameof(CustomFireUtility.ChanceToStartCustomFireIn))]
    public static class CustomFireUtility_ChanceToStartCustomFireIn_Patch
    {
        public static void Postfix(IntVec3 c, Map map, CustomFireDef customFireDef, ref float __result)
        {
            if (__result <= 0f || !FF_Core.IsVanillaLike(customFireDef))
            {
                return;
            }
            // Fires with replacesFire put out the vanilla fire themselves.
            if (FireUtil.StaticCustomFireAt(c, map) != null || (!customFireDef.replacesFire && FireUtil.HasStaticVanillaFire(c, map)))
            {
                __result = 0f;
            }
        }
    }

    // VEF has its own right-click options for custom fires, so the vanilla ones must only see vanilla fire.
    [HarmonyPatch(typeof(FloatMenuOptionProvider_ExtinguishFires), "GetSingleOption")]
    public static class FloatMenuOptionProvider_ExtinguishFires_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(
                AccessTools.Method(typeof(FireUtility), nameof(FireUtility.IsBurning), new[] { typeof(TargetInfo) }),
                AccessTools.Method(typeof(FireUtil), nameof(FireUtil.IsBurningVanilla), new[] { typeof(TargetInfo) }));
        }
    }

    [HarmonyPatch(typeof(FloatMenuOptionProvider_PutOutFireOnPawn), "GetSingleOptionFor", typeof(Pawn), typeof(FloatMenuContext))]
    public static class FloatMenuOptionProvider_PutOutFireOnPawn_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return VanillaBurningCheck.Apply(instructions);
        }
    }

    // The vanilla code destroys the attached vanilla fire without a null check.
    [HarmonyPatch(typeof(Hediff_Shambler), nameof(Hediff_Shambler.TickInterval))]
    public static class Hediff_Shambler_TickInterval_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return VanillaBurningCheck.Apply(instructions);
        }

        public static void Postfix(Hediff_Shambler __instance)
        {
            Pawn pawn = __instance.pawn;
            if (pawn == null || !pawn.Spawned || pawn.Downed)
            {
                return;
            }
            CustomFire fire = FireUtil.AttachedCustomFire(pawn);
            if (fire != null && Rand.MTBEventOccurs(45f, 60f, 1f))
            {
                fire.Destroy();
                pawn.records.Increment(RecordDefOf.FiresExtinguished);
            }
        }
    }

    // These nodes stop group and reaction jobs for burning pawns. A fire that causes no panic must not do that.
    [HarmonyPatch]
    public static class ThinkNode_CanDoJobNow_Patch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(ThinkNode_ConditionalCanDoLordJobNow), "Satisfied");
            yield return AccessTools.Method(typeof(ThinkNode_ConditionalCanDoConstantThinkTreeJobNow), "Satisfied");
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return VanillaBurningCheck.Replace(instructions, typeof(FireUtil), nameof(FireUtil.IsBurningAndPanicking));
        }
    }

    public static class VanillaBurningCheck
    {
        /// <summary>Makes the code see only vanilla fire.</summary>
        public static IEnumerable<CodeInstruction> Apply(IEnumerable<CodeInstruction> instructions)
        {
            return Replace(instructions, typeof(FireUtil), nameof(FireUtil.IsBurningVanilla));
        }

        /// <summary>Swaps every call of IsBurning(Thing) for the given method, which must take a Thing too.</summary>
        public static IEnumerable<CodeInstruction> Replace(IEnumerable<CodeInstruction> instructions, Type type, string method)
        {
            Type[] parameters = { typeof(Thing) };
            return instructions.MethodReplacer(
                AccessTools.Method(typeof(FireUtility), nameof(FireUtility.IsBurning), parameters),
                AccessTools.Method(type, method, parameters));
        }
    }
}
