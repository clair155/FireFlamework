using Verse;
using Verse.AI;

namespace FireFlamework
{
    public class JobGiver_ExtinguishModSelf : ThinkNode_JobGiver
    {
        private const float ActivateChance = 0.1f;

        public override Job TryGiveJob(Pawn pawn)
        {
            if (Rand.Value < 0.1f)
            {
                if (pawn.HasAnyModFires(out FireFrame fire) && fire.CanBeExtinguished())
                {
                    return JobMaker.MakeJob(FF_DefOf.ExtinguishModSelf, fire);
                }
            }
            return null;
        }
    }
}
