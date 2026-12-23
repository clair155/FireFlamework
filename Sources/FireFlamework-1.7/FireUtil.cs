using System;
using System.Collections.Generic;
using RimWorld;
using VEF.Things;
using Verse;

namespace FireFlamework
{
    public static class FireUtil
    {
        /// <summary>First vanilla-like custom fire lying in the cell (not attached to a pawn).</summary>
        public static CustomFire StaticCustomFireAt(IntVec3 c, Map map)
        {
            List<Thing> list = map.thingGrid.ThingsListAt(c);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is CustomFire { parent: null } fire && FF_Core.IsVanillaLike(fire))
                {
                    return fire;
                }
            }
            return null;
        }

        /// <summary>First vanilla-like custom fire attached to the thing.</summary>
        public static CustomFire AttachedCustomFire(Thing t)
        {
            return FindAttachedCustomFire(t, fire => FF_Core.IsVanillaLike(fire));
        }

        /// <summary>First custom fire attached to the thing that matches, vanilla-like or not.</summary>
        public static CustomFire FindAttachedCustomFire(Thing t, Predicate<CustomFire> match)
        {
            List<AttachableThing> attachments = t.TryGetComp<CompAttachBase>()?.attachments;
            if (attachments == null)
            {
                return null;
            }
            for (int i = 0; i < attachments.Count; i++)
            {
                if (attachments[i] is CustomFire fire && match(fire))
                {
                    return fire;
                }
            }
            return null;
        }

        public static bool AnyVanillaLikeFireOn(Map map)
        {
            List<CustomFireDef> defs = FF_Core.VanillaLikeFires;
            for (int i = 0; i < defs.Count; i++)
            {
                if (map.listerThings.ThingsOfDef(defs[i]).Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>IsBurning without the fires that do not make the pawn panic (causesPanic false).</summary>
        public static bool IsBurningAndPanicking(Thing t)
        {
            if (!t.IsBurning())
            {
                return false;
            }
            if (!(t is Pawn pawn) || IsBurningVanilla(t))
            {
                return true;
            }
            if (FindAttachedCustomFire(pawn, fire => FF_Core.IsVanillaLike(fire) && fire.CausesPanic((Pawn)fire.parent)) != null)
            {
                return true;
            }
            // Pawns larger than one cell also count as burning when a fire lies in one of their cells.
            return pawn.def.size != IntVec2.One && StandsInPanicFire(pawn);
        }

        private static bool StandsInPanicFire(Pawn pawn)
        {
            foreach (IntVec3 c in pawn.OccupiedRect())
            {
                CustomFire fire = StaticCustomFireAt(c, pawn.Map);
                if (fire != null && fire.CausesPanic(pawn))
                {
                    return true;
                }
            }
            return false;
        }

        // The methods below are FireUtility.IsBurning without our patch.
        // Vanilla code that goes on to use the vanilla Fire object has to call these instead.

        public static bool IsBurningVanilla(Thing t)
        {
            if (t.Destroyed || !t.Spawned)
            {
                return false;
            }
            if (t is Pawn && t.def.size == IntVec2.One)
            {
                return t.HasAttachment(ThingDefOf.Fire);
            }
            foreach (IntVec3 c in t.OccupiedRect())
            {
                if (HasStaticVanillaFire(c, t.Map))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsBurningVanilla(TargetInfo t)
        {
            return t.HasThing ? IsBurningVanilla(t.Thing) : HasStaticVanillaFire(t.Cell, t.Map);
        }

        public static bool HasStaticVanillaFire(IntVec3 c, Map map)
        {
            List<Thing> list = map.thingGrid.ThingsListAt(c);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is Fire { parent: null })
                {
                    return true;
                }
            }
            return false;
        }
    }
}
