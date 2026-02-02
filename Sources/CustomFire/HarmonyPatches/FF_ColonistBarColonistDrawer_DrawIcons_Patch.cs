using FireFlamework;
using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawIcons")]
    public static class FF_ColonistBarColonistDrawer_DrawIcons_Patch
    {

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = instructions.ToList();
            for (int i = 0; i < codes.Count; i++)
            {
                CodeInstruction code = codes[i];
                yield return code;
                object operand = code.operand;
                if (operand is MethodInfo info && info.ToString().Contains("Void Clear()"))
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_2);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FF_ColonistBarColonistDrawer_DrawIcons_Patch), "LoadIconIfBurning"));
                }
            }
        }

        private static void LoadIconIfBurning(Pawn pawn)
        {
            if(FF_Core.FireIcon == null)
            {
                return;
            }

            if (pawn.IsAnyModBurning(out FireFrame thing))
            {
                if (FF_Core.FireIcon.TryGetValue(thing.GetType(), out var tex))
                {
                    ColonistBarColonistDrawer.tmpIconsToDraw.Add(new ColonistBarColonistDrawer.IconDrawCall(tex, "ActivityIconAnyBurning".Translate(thing.Ext?.FireAdjective)));
                }
            }
        }

    }
}
