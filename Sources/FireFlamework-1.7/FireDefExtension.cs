using Verse;

namespace FireFlamework
{
    /// <summary>
    /// Optional settings for a VEF CustomFireDef. Everything left out falls back to the vanilla look.
    /// </summary>
    public class FireDefExtension : DefModExtension
    {
        public FleckDef SmokeFleckDef;

        public FleckDef MicroSparksFleckDef;

        public FleckDef FireGlowFleckDef;

        /// <summary>Colonist bar icon for pawns on this fire.</summary>
        public string FireIconPath;

        /// <summary>Used in the icon tooltip ("{0} burning"). Defaults to the label of the fire.</summary>
        public string FireAdjective;

        /// <summary>
        /// If false, the game does not see this fire as "burning": pawns do not avoid it or flee from it,
        /// and vanilla fire can burn in the same place.
        /// </summary>
        public bool TreatAsVanillaFire = true;

        public bool HasCustomFlecks => SmokeFleckDef != null || MicroSparksFleckDef != null || FireGlowFleckDef != null;
    }
}
