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
    [HarmonyPatch(typeof(FireUtility), "ChanceToStartFireIn")]
    public static class VF_FireUtility_ChanceToStartFireIn_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> codes = instructions.ToList();
            Label label = il.DefineLabel();
            for (int i = 0; i < codes.Count; i++)
            {
                yield return codes[i];
                if (codes[i].opcode == OpCodes.Ldloc_3 && codes[i + 1].opcode == OpCodes.Isinst)
                {
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(VF_FireUtility_ChanceToStartFireIn_Patch), "IfNotBurning"));
                    yield return new CodeInstruction(OpCodes.Brfalse_S, label);
                    yield return new CodeInstruction(OpCodes.Ldc_R4, 0f);
                    yield return new CodeInstruction(OpCodes.Ret);
                    yield return new CodeInstruction(OpCodes.Ldloc_3)
                    {
                        labels = { label }
                    };
                }
            }
        }
        public static bool IfNotBurning(Thing thing)
        {
            return thing is FireFrame;
        }
    }
}
