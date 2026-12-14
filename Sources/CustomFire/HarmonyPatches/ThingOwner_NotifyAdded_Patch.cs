using HarmonyLib;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(ThingOwner), "NotifyAdded")]
    public static class ThingOwner_NotifyAdded_Patch
    {
        public static void Postfix(Thing item, ThingOwner __instance)
        {
            if (ThingOwnerUtility.ShouldAutoExtinguishInnerThings(__instance.owner) && item.HasAnyModFires(out FireFrame fire))
            {
                fire.Destroy();
            }
        }
    }
}
