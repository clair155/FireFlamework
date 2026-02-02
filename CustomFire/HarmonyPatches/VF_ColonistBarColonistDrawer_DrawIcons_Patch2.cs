using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using FireFlamework;
using RimWorld;
using Verse;
using System;
using FireFlamework;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawIcons")]
    public static class VF_ColonistBarColonistDrawer_DrawIcons_Patch2
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(AccessTools.Method(typeof(FireUtility), "IsBurning", new Type[1] { typeof(Thing) }), AccessTools.Method(typeof(UtilityForFires), "IsBurningOriginal", new Type[1] { typeof(Thing) }));
        }
    }
}
