using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using VEF.Things;
using Verse;

namespace FireFlamework
{
    [StaticConstructorOnStartup]
    public static class FF_Core
    {
        /// <summary>Custom fires that should behave like vanilla fire for the rest of the game.</summary>
        public static readonly List<CustomFireDef> VanillaLikeFires = new List<CustomFireDef>();

        private static readonly HashSet<ThingDef> vanillaLikeFireSet = new HashSet<ThingDef>();

        public static readonly Dictionary<ThingDef, Texture2D> FireIcons = new Dictionary<ThingDef, Texture2D>();

        public static bool AnyCustomFlecks { get; private set; }

        static FF_Core()
        {
            List<CustomFireDef> defs = DefDatabase<CustomFireDef>.AllDefsListForReading;
            if (defs.Count == 0)
            {
                return;
            }
            foreach (CustomFireDef def in defs)
            {
                RegisterFire(def, def.GetModExtension<FireDefExtension>());
            }
            PatchEach(new Harmony("com.Eclair155.FireFlamework"));
        }

        private static void RegisterFire(CustomFireDef def, FireDefExtension ext)
        {
            if (ext == null || ext.TreatAsVanillaFire)
            {
                VanillaLikeFires.Add(def);
                vanillaLikeFireSet.Add(def);
                // The vanilla Fire def has both. They let safe paths avoid the fire and pawns beat it around corners.
                def.pathfinderDangerous = true;
                def.canInteractThroughCorners = true;
            }
            if (ext == null)
            {
                return;
            }
            AnyCustomFlecks |= ext.HasCustomFlecks;
            if (!ext.FireIconPath.NullOrEmpty())
            {
                Texture2D icon = ContentFinder<Texture2D>.Get(ext.FireIconPath);
                if (icon != null)
                {
                    FireIcons[def] = icon;
                }
            }
        }

        // One failed patch must not stop the others.
        private static void PatchEach(Harmony harmony)
        {
            foreach (Type type in AccessTools.GetTypesFromAssembly(Assembly.GetExecutingAssembly()))
            {
                if (!type.HasAttribute<HarmonyPatch>())
                {
                    continue;
                }
                try
                {
                    harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception e)
                {
                    Log.Error("[FireFlamework] Failed to apply " + type.Name + ":\n" + e);
                }
            }
        }

        public static bool IsVanillaLike(Thing thing)
        {
            return thing is CustomFire && IsVanillaLike(thing.def);
        }

        public static bool IsVanillaLike(ThingDef def)
        {
            return vanillaLikeFireSet.Contains(def);
        }
    }
}
