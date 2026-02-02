using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace FireFlamework
{
    [DefOf]
    public class FF_DefOf
    {
        public static JobDef ExtinguishModFiresNearby;

        public static JobDef ExtinguishModSelf;

        public static JobDef BeatModFire;

        static FF_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FF_DefOf));
        }
    }
}
