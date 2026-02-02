using HarmonyLib;
using UnityEngine;
using Verse;

namespace FireFlamework
{
    [HarmonyPatch(typeof(DebugThingPlaceHelper), "DebugSpawn")]
    public static class FF_DebugThingPlaceHelper_DebugSpawn_Patch
    {
        [HarmonyPostfix]
        public static void VF_DebugSpawn(ThingDef def, IntVec3 c)
        {
            FireFrame firstThing = c.GetFirstThing<FireFrame>(Find.CurrentMap);
            if (firstThing != null)
            {
                firstThing.fireSize = Mathf.Min(firstThing.fireSize + 0.1f, 1.75f);
                return;
            }
        }
    }
}
