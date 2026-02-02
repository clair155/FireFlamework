using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using FireFlamework;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(PathGrid))]
    [HarmonyPatch("CalculatedCostAt")]
    public static class FF_PathGrid_CalculatedCostAt_Patch
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            bool patched = false;
            var codes = new List<CodeInstruction>(instructions);
            for (int i = 0; i < codes.Count; i++)
            {
                yield return codes[i];
                if (!patched && codes[i].opcode == OpCodes.Stloc_3 && codes[i - 1].Calls(AccessTools.Method(typeof(ThingGrid), "ThingsListAtFast", new Type[1] { typeof(IntVec3) })))
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_3); //List<Thing> list
                    yield return new CodeInstruction(OpCodes.Ldloc_S, 12); //IntVec3 intVec
                    yield return new CodeInstruction(OpCodes.Callvirt, AccessTools.Method(typeof(FF_PathGrid_CalculatedCostAt_Patch), "VF_CalculatedCostAt"));
                    yield return new CodeInstruction(OpCodes.Ldloc_0); //num
                    yield return new CodeInstruction(OpCodes.Add); //add a value that my method returned to num here.
                    yield return new CodeInstruction(OpCodes.Stloc_0); //added num
                    patched = true;
                }
            }
        }

        public static int VF_CalculatedCostAt(List<Thing> list, IntVec3 intVec)
        {
            int num2 = 0;
            FireFrame fire = null;
            foreach (Thing thing in list)
            {
                if (thing is FireFrame)
                {
                    fire = (FireFrame)thing;
                    break;
                }
            }
            if (fire != null && fire.parent == null)
            {
                num2 = (intVec.x != 0 || intVec.z != 0) ? 150 : 1000;
            }
            return num2;
        }
    }
}
