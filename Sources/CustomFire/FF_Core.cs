using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace FireFlamework
{
    [StaticConstructorOnStartup]
    public static class FF_Core
    {
        public static readonly List<ThingDef> AllModFireThings = DefDatabase<ThingDef>.AllDefsListForReading
    .Where((ThingDef td) => td.GetModExtension<FireDefExtension>() is FireDefExtension ext && ext != null)
    .ToList();

        public static readonly List<ThingDef> AllFireThings = DefDatabase<ThingDef>.AllDefsListForReading
    .Where((ThingDef td) => (td.GetModExtension<FireDefExtension>() is FireDefExtension ext && ext != null) || td == ThingDefOf.Fire)
    .ToList();

        public static Harmony harmonyInstance;

        public static Dictionary<Type, Texture2D> FireIcon = new Dictionary<Type, Texture2D>();

        static FF_Core()
        {
            foreach (ThingDef fireDef in AllModFireThings)
            {
                string path = fireDef.GetModExtension<FireDefExtension>().FireIconPath;
                if (!path.NullOrEmpty())
                {
                    FireIcon.Add(fireDef.thingClass, ContentFinder<Texture2D>.Get(path));
                }
            }
            harmonyInstance = new Harmony("com.Eclair155.EclairPaches");
            harmonyInstance.PatchAll();
        }
    }
}
