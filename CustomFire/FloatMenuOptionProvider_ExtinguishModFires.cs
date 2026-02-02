using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;

namespace FireFlamework
{
    public class FloatMenuOptionProvider_ExtinguishModFires : FloatMenuOptionProvider
    {
        public override bool Drafted => true;

        public override bool Undrafted => true;

        public override bool Multiselect => true;

        public override bool RequiresManipulation => true;

        public override FloatMenuOption GetSingleOption(FloatMenuContext context)
        {
            if (!new TargetInfo(context.ClickedCell, context.FirstSelectedPawn.Map).IsAnyModBurning(out FireFrame fire) || !fire.CanBeExtinguished())
            {
                return null;
            }
            bool flag = false;
            AcceptanceReport acceptanceReport = null;
            foreach (Pawn validSelectedPawn in context.ValidSelectedPawns)
            {
                acceptanceReport = PawnCanExtinguish(validSelectedPawn, context.ClickedCell);
                if (acceptanceReport.Accepted)
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                return new FloatMenuOption(string.Format("{0}: {1}", "CannotGenericWorkCustom".Translate(WorkGiverDefOf.FightFires.label), acceptanceReport.Reason), null);
            }
            List<FireFrame> list = context.ClickedCell.GetModFiresNearCell(context.FirstSelectedPawn.Map).Where((FireFrame fire2) => fire2.CanBeExtinguished()).ToList();
            return new FloatMenuOption("ExtinguishFiresNearby".Translate(), delegate
            {
                foreach (Pawn validSelectedPawn2 in context.ValidSelectedPawns)
                {
                    if (PawnCanExtinguish(validSelectedPawn2, context.ClickedCell).Accepted)
                    {
                        Job job = JobMaker.MakeJob(FF_DefOf.ExtinguishModFiresNearby);
                        foreach (Thing item in list)
                        {
                            job.AddQueuedTarget(TargetIndex.A, item);
                        }
                        validSelectedPawn2.jobs.TryTakeOrderedJob(job, JobTag.Misc);
                    }
                }
            }, list.FirstOrDefault().def);
        }

        private AcceptanceReport PawnCanExtinguish(Pawn pawn, IntVec3 cell)
        {
            if (pawn.WorkTypeIsDisabled(WorkTypeDefOf.Firefighter))
            {
                return "IncapableOf".Translate().CapitalizeFirst() + " " + WorkTypeDefOf.Firefighter.gerundLabel;
            }
            if (!pawn.CanReach(cell, PathEndMode.ClosestTouch, Danger.Deadly) && (!cell.TryGetFirstThing<FireFrame>(pawn.Map, out var thing) || !pawn.CanReach(thing, PathEndMode.ClosestTouch, Danger.Deadly)))
            {
                return "NoPath".Translate().CapitalizeFirst();
            }
            if (!cell.InAllowedArea(pawn))
            {
                return "CannotPrioritizeForbiddenOutsideAllowedArea".Translate() + " ( " + pawn.playerSettings.EffectiveAreaRestrictionInPawnCurrentMap.Label + ")";
            }
            return true;
        }
    }
}
