using FireFlamework;
using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(FireUtility), "ContainsStaticFire")]
    public static class FF_FireUtility_ContainsStaticFire_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> codes = instructions.ToList();
            Label label = il.DefineLabel();
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldloc_1 && codes[i + 1].opcode == OpCodes.Ldc_I4_1)
                {
                    List<Label> labels = codes[i].ExtractLabels();
                    yield return new CodeInstruction(OpCodes.Ldloc_0).WithLabels(labels);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FF_FireUtility_ContainsStaticFire_Patch), "ContainsAnyStaticFires"));
                    yield return new CodeInstruction(OpCodes.Brfalse_S, label);
                    yield return new CodeInstruction(OpCodes.Ldc_I4_1);
                    yield return new CodeInstruction(OpCodes.Ret);
                    yield return new CodeInstruction(OpCodes.Ldloc_1)
                    {
                        labels = { label }
                    };
                }
                else
                {
                    yield return codes[i];
                }
            }
        }

        private static bool ContainsAnyStaticFires(List<Thing> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (FF_Core.AllModFireThings.Contains(list[i].def) && list[i] is AttachableThing t && t.parent == null)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
