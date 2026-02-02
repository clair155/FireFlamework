using HarmonyLib;
using RimWorld;
using Verse;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Linq;
using System.Reflection;
using FireFlamework;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(FireUtility), "IsBurning", new Type[1] { typeof(Thing) })]
    public static class VF_FireUtility_IsBurning_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> codes = instructions.ToList();
            MethodInfo hasAttachment = AccessTools.Method(typeof(AttachmentUtility), "HasAttachment");
            MethodInfo hasAnyModFires = AccessTools.Method(typeof(UtilityForFires), "HasAnyModFires");
            Label label = il.DefineLabel();
            //LocalBuilder outLocal = il.DeclareLocal(typeof(bool));
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ret && codes[i - 1].Calls(hasAttachment))
                {
                    yield return new CodeInstruction(OpCodes.Brtrue_S, label);

                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Ldloca_S, 0);
                    yield return new CodeInstruction(OpCodes.Call, hasAnyModFires);
                    yield return new CodeInstruction(OpCodes.Brtrue_S, label);

                    yield return new CodeInstruction(OpCodes.Ldc_I4_0);
                    yield return new CodeInstruction(OpCodes.Ret);

                    yield return new CodeInstruction(OpCodes.Ldc_I4_1)
                    {
                        labels = { label }
                    };
                    yield return new CodeInstruction(OpCodes.Ret);
                }
                else
                {
                    yield return codes[i];
                }
            }
        }
    }
}
