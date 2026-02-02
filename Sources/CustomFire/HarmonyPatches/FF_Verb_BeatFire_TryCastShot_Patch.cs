using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace FireFlamework.HarmonyPatches
{
    [HarmonyPatch(typeof(Verb_BeatFire), "TryCastShot")]
    public static class FF_Verb_BeatFire_TryCastShot_Patch
    {
        public static bool Prefix(Verb_BeatFire __instance, ref bool __result)
        {
            if (((Verb)__instance).currentTarget.Thing is FireFrame fire)
            {
                DamageDef damageDef = fire.Ext?.extinguishDamageDef;
                //if (damageDef == null)
                //{
                //    __result = false;
                //    return false;
                //}
                Pawn casterPawn = __instance.CasterPawn;
                if (casterPawn.stances.FullBodyBusy || fire.TicksSinceSpawn == 0)
                {
                    __result = false;
                    return false;
                }
                fire.TakeDamage(new DamageInfo(damageDef, 16f, 0f, -1f, __instance.caster));
                casterPawn.Drawer.Notify_MeleeAttackOn(fire);
                __result = true;
                return false;
            }
            return true;
        }
    }
}
