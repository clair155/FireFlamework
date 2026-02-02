using FireFlamework;
using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(JobDriver_Wait), "CheckForAutoAttack")]
    public static class FF_JobDriver_Wait_CheckForAutoAttack_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> codes = instructions.ToList();
            MethodInfo inMentalState = AccessTools.PropertyGetter(typeof(Pawn), "InMentalState");
            FieldInfo pawn = AccessTools.Field(typeof(JobDriver), "pawn");
            Label label = il.DefineLabel();
            LocalBuilder local = il.DeclareLocal(typeof(FireFrame));
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldloc_2 && codes[i + 4].Calls(inMentalState))
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_S, local);
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Ldfld, pawn);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FF_JobDriver_Wait_CheckForAutoAttack_Patch), "If2"));
                    yield return new CodeInstruction(OpCodes.Brfalse_S, label);
                    //yield return new CodeInstruction(OpCodes.Pop);
                    yield return new CodeInstruction(OpCodes.Ret);
                    yield return new CodeInstruction(OpCodes.Ldloc_2)
                    {
                        labels = { label }
                    };
                }
                else
                {
                    yield return codes[i];
                }

                if (codes[i].opcode == OpCodes.Ldnull && codes[i + 1].opcode == OpCodes.Stloc_2)
                {
                    yield return new CodeInstruction(OpCodes.Stloc_S, local);
                    yield return new CodeInstruction(OpCodes.Ldnull);
                }
                if (codes[i].opcode == OpCodes.Ldloc_1 && codes[i + 5].opcode == OpCodes.Isinst)
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_S, 5); // Thing
                    yield return new CodeInstruction(OpCodes.Ldloc_S, 6); // int j
                    yield return codes[i + 4].Clone(); // Thing thingList(j)
                    yield return new CodeInstruction(OpCodes.Ldloc_S, local); // FireFrame fire
                    yield return new CodeInstruction(OpCodes.Ldloc_3); // int i
                    yield return new CodeInstruction(OpCodes.Ldarg_0); // this
                    yield return new CodeInstruction(OpCodes.Ldfld, pawn); // Pawn pawn
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FF_JobDriver_Wait_CheckForAutoAttack_Patch), "If"));
                    yield return new CodeInstruction(OpCodes.Stloc_S, local);
                    yield return new CodeInstruction(OpCodes.Ldloc_1);
                }
            }
        }

        private static FireFrame If(bool flag2, Thing thing, FireFrame fire, int i, Pawn pawn)
        {
            if (flag2 && thing is FireFrame fire2 && fire2.CanBeExtinguished() && (fire == null || fire2.fireSize < fire.fireSize || i == 8) && (fire2.parent == null || fire2.parent != pawn))
            {
                return fire2;
            }
            return fire;
        }

        private static bool If2(FireFrame fire, Pawn pawn)
        {
            if (fire != null && (!pawn.InMentalState || pawn.MentalState.def.allowBeatfire))
            {
                return UtilityForFires.TryBeatFire(pawn, fire);
            }
            return false;
        }


    }
}
