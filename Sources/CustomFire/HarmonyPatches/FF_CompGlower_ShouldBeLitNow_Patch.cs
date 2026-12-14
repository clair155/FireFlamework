using HarmonyLib;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(CompGlower), "ShouldBeLitNow", MethodType.Getter)]
    public static class FF_CompGlower_ShouldBeLitNow_Patch
    {
        private static void Postfix(CompGlower __instance, ref bool __result)
        {
            if(__instance.parent.IsAnyFires())
            {
                if(((AttachableThing)__instance.parent).parent is Pawn)
                {
                    __result = false;
                }
            }
        }
    }
}
