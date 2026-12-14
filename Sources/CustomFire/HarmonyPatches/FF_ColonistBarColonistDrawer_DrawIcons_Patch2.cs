using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawIcons")]
    public static class FF_ColonistBarColonistDrawer_DrawIcons_Patch2
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(AccessTools.Method(typeof(FireUtility), "IsBurning", new Type[1] { typeof(Thing) }), AccessTools.Method(typeof(UtilityForFires), "IsBurningOriginal", new Type[1] { typeof(Thing) }));
        }
    }
}
