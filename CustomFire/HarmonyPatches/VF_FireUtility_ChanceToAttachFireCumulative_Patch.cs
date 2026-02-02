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
    [HarmonyPatch(typeof(FireUtility), "ChanceToAttachFireCumulative")]
    public static class VF_FireUtility_ChanceToAttachFireCumulative_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> codes = instructions.ToList();
            MethodInfo methodinfo = AccessTools.Method(typeof(AttachmentUtility), "HasAttachment");
            Label label = il.DefineLabel();
            for (int i = 0; i < codes.Count; i++)
            {
                
                yield return codes[i];
                if (codes[i].opcode == OpCodes.Ldarg_0 && codes[i + 2].Calls(methodinfo))
                {
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(VF_FireUtility_ChanceToAttachFireCumulative_Patch), "IfNotBurning"));
                    yield return new CodeInstruction(OpCodes.Brfalse_S, label);
                    yield return new CodeInstruction(OpCodes.Ldc_R4, 0f);
                    yield return new CodeInstruction(OpCodes.Ret);
                    yield return new CodeInstruction(OpCodes.Ldarg_0)
                    {
                        labels = { label }
                    };
                }
            }
        }
        private static bool IfNotBurning(Thing t)
        {
            return t.HasAnyModFires(out _);
        }
    }
}
