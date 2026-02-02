using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using System.Linq;
using System;
using FireFlamework;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(Hediff_Shambler), "TickInterval")]
    public static class VF_Hediff_Shambler_TickInterval_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(AccessTools.Method(typeof(FireUtility), "IsBurning", new Type[1] { typeof(Thing) }), AccessTools.Method(typeof(UtilityForFires), "IsBurningOriginal", new Type[1] { typeof(Thing) }));
        }

        public static void Postfix(Hediff_Shambler __instance)
        {
            if (__instance.pawn.IsAnyModBurning(out FireFrame thing) && !__instance.pawn.Downed && Rand.MTBEventOccurs(45f, 60f, 1f))
            {
                (__instance.pawn.GetAttachment(thing.def)).Destroy();
                __instance.pawn.records.Increment(RecordDefOf.FiresExtinguished);
            }
        }
    }
}
