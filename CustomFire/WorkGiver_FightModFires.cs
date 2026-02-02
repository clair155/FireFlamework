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
    internal class WorkGiver_FightModFires : WorkGiver_Scanner
    {
        public const int NearbyPawnRadius = 15;

        private const int MaxReservationCheckDistance = 15;

        private const float HandledDistance = 5f;

        //public override ThingRequest PotentialWorkThingRequest
        //{
        //    get
        //    {
        //        List<Map> maps = Find.Maps;
        //        for (int i = 0; i < maps.Count; i++)
        //        {
        //            List<Thing> list = maps[i].listerThings.AllThings.Where((Thing t) => t is FireFrame).ToList();
        //            return ThingRequest.ForDef(list.FirstOrDefault().def);
        //        }
        //        return ThingRequest.ForGroup(ThingRequestGroup.Undefined);
        //    }
        //}

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return pawn.Map.listerThings.AllThings.Where((Thing t) => t is FireFrame f && f.CanBeExtinguished());
        }

        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override Danger MaxPathDanger(Pawn pawn)
        {
            return Danger.Deadly;
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!(t is FireFrame fire))
            {
                return false;
            }
            if (fire.parent is Pawn pawn2)
            {
                if (pawn2 == pawn)
                {
                    return false;
                }
                if ((pawn2.Faction == null || pawn2.Faction != pawn.Faction) && (pawn2.HostFaction == null || (pawn2.HostFaction != pawn.Faction && pawn2.HostFaction != pawn.HostFaction)))
                {
                    return false;
                }
                if (!pawn.Map.areaManager.Home[fire.Position] && IntVec3Utility.ManhattanDistanceFlat(pawn.Position, pawn2.Position) > 15)
                {
                    return false;
                }
                if (!pawn.CanReach(pawn2, PathEndMode.Touch, Danger.Deadly))
                {
                    return false;
                }
            }
            else
            {
                if (pawn.WorkTagIsDisabled(WorkTags.Firefighting))
                {
                    JobFailReason.Is("IncapableOfFirefighting".Translate());
                    return false;
                }
                if (!pawn.Map.areaManager.Home[fire.Position])
                {
                    JobFailReason.Is(WorkGiver_FixBrokenDownBuilding.NotInHomeAreaTrans);
                    return false;
                }
            }
            if ((pawn.Position - fire.Position).LengthHorizontalSquared > 225 && !pawn.CanReserve(fire, 1, -1, null, forced))
            {
                return false;
            }
            if (!forced && FireIsBeingHandled(fire, pawn))
            {
                return false;
            }
            return true;
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(FF_DefOf.BeatModFire, t);
        }

        public static bool FireIsBeingHandled(FireFrame f, Pawn potentialHandler)
        {
            if (!f.Spawned)
            {
                return false;
            }
            return f.Map.reservationManager.FirstRespectedReserver(f, potentialHandler)?.Position.InHorDistOf(f.Position, 5f) ?? false;
        }
    }
}
