using RimWorld;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;
using static System.Net.Mime.MediaTypeNames;

namespace FireFlamework
{
    public static class UtilityForFires
    {

        public static readonly List<FireFrame> fireList = new List<FireFrame>();

        //public static bool IsAnyModFires(this Thing t)
        //{
        //    return t is FireFrame;
        //}

        public static bool IsAnyFires(this Thing t)
        {
            return t is FireFrame || t is Fire;
        }

        public static List<AttachableThing> GetAttachments(this Thing t)
        {
            return t.TryGetComp<CompAttachBase>()?.attachments ?? new List<AttachableThing>();
        }

        public static bool HasAnyModFires(this Thing t, out FireFrame thing)
        {
            thing = null;
            List<AttachableThing> list = t.GetAttachments();
            foreach (AttachableThing attachableThing in list)
            {
                if (attachableThing is FireFrame)
                {
                    thing = (FireFrame)attachableThing;
                    return true;
                }
            }
            return false;
        }

        public static bool HasAnyFires(this Thing t, out AttachableThing thing)
        {
            thing = null;
            List<AttachableThing> list = t.GetAttachments();
            foreach (AttachableThing attachableThing in list)
            {
                if (attachableThing.IsAnyFires())
                {
                    thing = attachableThing;
                    return true;
                }
            }
            return false;
        }

        public static bool IsAnyModBurning(this TargetInfo t, out FireFrame thing)
        {
            thing = null;
            if (t.HasThing)
            {
                if (t.Thing.IsAnyModBurning(out FireFrame t2))
                {
                    thing = t2;
                    return true;
                }
            }

            if (t.Cell.ContainsAnyModStaticFire(t.Map, out FireFrame t3))
            {
                thing = t3;
                return true;
            }

            return false;
        }

        public static bool IsAnyModBurning(this Thing t, out FireFrame thing)
        {
            thing = null;
            if (t.Destroyed || !t.Spawned)
            {
                return false;
            }

            if (t.def.size == IntVec2.One)
            {
                if (t is Pawn)
                {
                    if (t.HasAnyModFires(out FireFrame t2))
                    {
                        thing = t2;
                        return true;
                    }
                }

                if (t.Position.ContainsAnyModStaticFire(t.Map, out FireFrame t3))
                {
                    thing = t3;
                    return true;
                }
            }

            foreach (IntVec3 item in t.OccupiedRect())
            {
                if (item.ContainsAnyModStaticFire(t.Map, out FireFrame t2))
                {
                    thing = t2;
                    return true;
                }
            }

            return false;
        }

        public static bool ContainsAnyModStaticFire(this IntVec3 c, Map map, out FireFrame thing)
        {
            thing = null;
            List<Thing> list = map.thingGrid.ThingsListAt(c);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is FireFrame fire && fire.parent == null)
                {
                    thing = fire;
                    return true;
                }
            }
            return false;
        }

        public static List<FireFrame> GetModFiresNearCell(this IntVec3 cell, Map map)
        {
            fireList.Clear();
            Room room = RegionAndRoomQuery.RoomAt(cell, map);
            Type type = null;
            if (room == null || room.Dereferenced || room.Fogged || room.IsHuge || room.TouchesMapEdge)
            {
                Region region = cell.GetRegion(map);
                if (region == null)
                {
                    List<Thing> list = map.thingGrid.ThingsListAt(cell);
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] is FireFrame fire && fire.parent == null && (type == null || type == fire.GetType()))
                        {
                            type = fire.GetType();
                            fireList.Add(fire);
                        }
                    }
                }
                else
                {
                    region.ListerThings.GetThingsOfType(fireList);
                }
            }
            else
            {
                List<Thing> containedAndAdjacentThings = room.ContainedAndAdjacentThings;
                for (int j = 0; j < containedAndAdjacentThings.Count; j++)
                {
                    if (containedAndAdjacentThings[j] is FireFrame item && (type == null || type == item.GetType()))
                    {
                        type = item.GetType();
                        fireList.Add(item);
                    }
                }
            }

            fireList.Shuffle();
            fireList.Swap(0, fireList.FindIndex(0, (FireFrame f) => f.Position == cell));
            return fireList;
        }

        public static bool TryBeatFire(Pawn pawn, FireFrame targetFire)
        {
            if (pawn.stances.FullBodyBusy)
            {
                return false;
            }
            return pawn.natives.BeatFireVerb.TryStartCastOn(targetFire);
        }

        public static bool CanBeExtinguished(this FireFrame targetFire)
        {
            return targetFire.Ext?.extinguishDamageDef != null;
        }

        public static Predicate<Thing> ModFireValidator(Pawn pawn)
        {
            return delegate (Thing t)
            {
                if (((AttachableThing)t).parent is Pawn)
                {
                    return false;
                }

                if (!pawn.CanReserve(t))
                {
                    return false;
                }

                if (!((FireFrame)t).CanBeExtinguished())
                {
                    return false;
                }

                return !pawn.WorkTagIsDisabled(WorkTags.Firefighting);
            };
        }

        public static bool IsBurningOriginal(this Thing t)
        {
            if (t.Destroyed || !t.Spawned)
            {
                return false;
            }
            if (t.def.size == IntVec2.One)
            {
                if (t is Pawn)
                {
                    return t.HasAttachment(ThingDefOf.Fire);
                }
                return t.Position.ContainsStaticFireOriginal(t.Map);
            }
            foreach (IntVec3 item in t.OccupiedRect())
            {
                if (item.ContainsStaticFireOriginal(t.Map))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsBurningOriginal(this TargetInfo t)
        {
            if (t.HasThing)
            {
                return t.Thing.IsBurningOriginal();
            }
            return t.Cell.ContainsStaticFireOriginal(t.Map);
        }

        public static bool ContainsStaticFireOriginal(this IntVec3 c, Map map)
        {
            List<Thing> list = map.thingGrid.ThingsListAt(c);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is Fire fire && fire.parent == null)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
