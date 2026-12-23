using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using VEF.Things;
using Verse;
using Verse.AI;

namespace FireFlamework.HarmonyPatches
{
    // Waiting or drafted pawns beat out custom fires next to them, as they do with vanilla fire.
    [HarmonyPatch(typeof(JobDriver_Wait), "CheckForAutoAttack")]
    public static class JobDriver_Wait_CheckForAutoAttack_Patch
    {
        // Runs after the melee check and before the ranged attack:
        //   if (TryBeatAdjacentCustomFire(this, fire)) return;
        //   if (fire != null && (!pawn.InMentalState || ...
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
            int mentalState = codes.FindIndex(code => code.Calls(AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.InMentalState))));
            int loadFire = mentalState < 0 ? -1 : codes.FindLastIndex(mentalState, code => code.opcode == OpCodes.Brfalse || code.opcode == OpCodes.Brfalse_S) - 1;
            if (loadFire < 0 || !codes[loadFire].IsLdloc())
            {
                Log.Error("[FireFlamework] JobDriver_Wait.CheckForAutoAttack has changed; pawns will not beat out custom fires while waiting.");
                return codes;
            }

            Label continueLabel = generator.DefineLabel();
            CodeInstruction original = codes[loadFire];
            List<CodeInstruction> added = new List<CodeInstruction>
            {
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(original),
                new CodeInstruction(original.opcode, original.operand),
                CodeInstruction.Call(typeof(JobDriver_Wait_CheckForAutoAttack_Patch), nameof(TryBeatAdjacentCustomFire)),
                new CodeInstruction(OpCodes.Brfalse, continueLabel),
                new CodeInstruction(OpCodes.Ret)
            };
            original.labels.Add(continueLabel);
            codes.InsertRange(loadFire, added);
            return codes;
        }

        public static bool TryBeatAdjacentCustomFire(JobDriver_Wait driver, Fire vanillaFire)
        {
            Pawn pawn = driver.pawn;
            // Vanilla fires first.
            if (vanillaFire != null || !CanBeatFires(pawn) || !FireUtil.AnyVanillaLikeFireOn(pawn.Map))
            {
                return false;
            }
            CustomFire target = AdjacentFireToBeat(pawn);
            if (target == null)
            {
                return false;
            }
            target.TryBeatFire(pawn);
            return true;
        }

        private static bool CanBeatFires(Pawn pawn)
        {
            return pawn.RaceProps.ToolUser && pawn.Faction == Faction.OfPlayer && !pawn.WorkTagIsDisabled(WorkTags.Firefighting)
                && (!pawn.InMentalState || pawn.MentalState.def.allowBeatfire);
        }

        // Same choice as vanilla: the smallest fire, but one in the pawn's own cell (index 8) wins.
        private static CustomFire AdjacentFireToBeat(Pawn pawn)
        {
            CustomFire target = null;
            for (int i = 0; i < 9; i++)
            {
                IntVec3 c = pawn.Position + GenAdj.AdjacentCellsAndInside[i];
                if (!c.InBounds(pawn.Map))
                {
                    continue;
                }
                List<Thing> things = c.GetThingList(pawn.Map);
                for (int j = 0; j < things.Count; j++)
                {
                    // useDefaultWorkGiver is off for fires that colonists should not fight on their own.
                    if (things[j] is CustomFire fire && FF_Core.IsVanillaLike(fire) && fire.Def.useDefaultWorkGiver
                        && fire.parent != pawn && (target == null || fire.fireSize < target.fireSize || i == 8))
                    {
                        target = fire;
                    }
                }
            }
            return target;
        }
    }
}
