using HarmonyLib;
using RimWorld;
using Verse;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection;
using System.Linq;
using FireFlamework;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider_ExtinguishFires), "GetSingleOption")]
    public static class VF_FloatMenuOptionProvider_ExtinguishFires_GetSingleOption_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(AccessTools.Method(typeof(FireUtility), "IsBurning", new Type[1] {typeof(TargetInfo)}), AccessTools.Method(typeof(UtilityForFires), "IsBurningOriginal", new Type[1] { typeof(TargetInfo) }));
        }
    }
}
