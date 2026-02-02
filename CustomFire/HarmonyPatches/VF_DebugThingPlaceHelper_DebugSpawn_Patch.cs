using CustomFire;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace CustomFire
{
    [HarmonyPatch(typeof(DebugThingPlaceHelper), "DebugSpawn")]
    public static class VF_DebugThingPlaceHelper_DebugSpawn_Patch
    {
        [HarmonyPostfix]
        public static void VF_DebugSpawn(ThingDef def, IntVec3 c)
        {
            if (CF_Core.AllFireThings.Contains(def))
            {
                DarkFire firstThing = c.GetFirstThing<DarkFire>(Find.CurrentMap);
                CurseFire firstThing2 = c.GetFirstThing<CurseFire>(Find.CurrentMap);
                if (firstThing != null)
                {
                    firstThing.fireSize = Mathf.Min(firstThing.fireSize + 0.1f, 1.75f);
                    return;
                }
                if (firstThing2 != null)
                {
                    firstThing2.fireSize = Mathf.Min(firstThing2.fireSize + 0.1f, 1.75f);
                    return;
                }
            }
        }
    }
}
