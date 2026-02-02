using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.Sound;

namespace FireFlamework
{
    public class FireFrame : AttachableThing, ISizeReporter
    {
        public int ticksSinceSpawn;

        public float fireSize = 0.1f;

        public int ticksSinceSpread;

        public float flammabilityMax = 0.5f;

        public Thing instigator;

        public int ticksUntilSmoke;

        public Sustainer sustainer;

        public static List<Thing> flammableList = new List<Thing>();

        public static int fireCount;

        public static int lastFireCountUpdateTick;

        public static IntRange SmokeIntervalRange = new IntRange(130, 200);

        public int TicksSinceSpawn => ticksSinceSpawn;

        public FireDefExtension Ext => def.GetModExtension<FireDefExtension>();

        public override string Label
        {
            get
            {
                if (parent != null)
                {
                    return "AnyFireOn".Translate(Ext.FireAdjective.ToLower(), parent.LabelCap, parent);
                }
                return def.label;
            }
        }

        public override string InspectStringAddon => "AnyBurning".Translate(Ext.FireAdjective) + " (" + "AnyFireSizeLower".Translate(Ext.FireAdjective.ToLower(), (fireSize * 100f).ToString("F0")) + ")";

        public virtual float SpreadInterval
        {
            get
            {
                float num = 150f - (fireSize - 1f) * 40f;
                if (num < 75f)
                {
                    num = 75f;
                }
                return num;
            }
        }

        public override int UpdateRateTicks => 15;

        public override bool ShouldBeLitNow()
        {
            return true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref ticksSinceSpawn, "ticksSinceSpawn", 0);
            Scribe_Values.Look(ref fireSize, "NepalmfireSize", 0f);
            Scribe_References.Look(ref instigator, "instigator");
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            RecalcPathsOnAndAroundMe(map);
            LessonAutoActivator.TeachOpportunity(ConceptDefOf.HomeArea, this, OpportunityType.Important);
        }

        public virtual float CurrentSize()
        {
            return fireSize;
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            if (sustainer != null)
            {
                if (sustainer.externalParams.sizeAggregator == null)
                {
                    sustainer.externalParams.sizeAggregator = new SoundSizeAggregator();
                }
                sustainer.externalParams.sizeAggregator.RemoveReporter(this);
            }
            Map map = base.Map;
            base.DeSpawn(mode);
            RecalcPathsOnAndAroundMe(map);
        }

        public virtual void RecalcPathsOnAndAroundMe(Map map)
        {
            IntVec3[] adjacentCellsAndInside = GenAdj.AdjacentCellsAndInside;
            for (int i = 0; i < adjacentCellsAndInside.Length; i++)
            {
                IntVec3 c = base.Position + adjacentCellsAndInside[i];
                if (c.InBounds(map))
                {
                    map.pathing.RecalculatePerceivedPathCostAt(c);
                }
            }
        }

        public override void AttachTo(Thing newParent)
        {
            base.AttachTo(newParent);
            if (newParent is Pawn pawn)
            {
                TaleRecorder.RecordTale(TaleDefOf.WasOnFire, pawn);
            }
        }

        public override void Tick()
        {
            if (sustainer != null && !sustainer.Ended)
            {
                sustainer.Maintain();
            }
        }

        public override void TickInterval(int delta)
        {
            ticksSinceSpawn += delta;
        }
    }
}
