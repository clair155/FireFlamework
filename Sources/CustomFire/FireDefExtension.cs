using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace FireFlamework
{
    public class FireDefExtension : DefModExtension
    {
        public FleckDef SmokeFleckDef;

        public FleckDef MicroSparksFleckDef;

        public FleckDef FireGlowFleckDef;

        public DamageDef extinguishDamageDef;

        public bool CanBePutOutNormally = true;

        public string FireIconPath;

        public string FireAdjective;
    }
}
