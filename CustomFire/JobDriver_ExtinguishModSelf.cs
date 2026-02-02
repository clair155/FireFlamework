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
    public class JobDriver_ExtinguishModSelf : JobDriver
    {
        protected FireFrame TargetFire => (FireFrame)job.targetA.Thing;

        public override string GetReport()
        {
            if (TargetFire != null && TargetFire.parent != null)
            {
                return "ReportExtinguishingFireOn".Translate(TargetFire.parent.LabelCap, TargetFire.parent.Named("TARGET"));
            }
            return "ReportExtinguishingFire".Translate();
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return true;
        }

        public override IEnumerable<Toil> MakeNewToils()
        {
            Toil toil = ToilMaker.MakeToil("MakeNewToils");
            toil.defaultCompleteMode = ToilCompleteMode.Delay;
            toil.defaultDuration = 150;
            yield return toil;
            Toil toil2 = ToilMaker.MakeToil("MakeNewToils");
            toil2.initAction = delegate
            {
                TargetFire.Destroy();
                pawn.records.Increment(RecordDefOf.FiresExtinguished);
            };
            toil2.FailOnDestroyedOrNull(TargetIndex.A);
            toil2.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return toil2;
        }
    }
}
