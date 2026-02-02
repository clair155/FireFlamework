using FireFlamework;
using RimWorld;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace FireFlamework
{
    public class Alert_AnyFireInHomeArea : Alert_Critical
    {
        private List<Thing> firesInHomeAreaResult = new List<Thing>();

        private StringBuilder sb = new StringBuilder();

        private List<Thing> FiresInHomeArea
        {
            get
            {
                firesInHomeAreaResult.Clear();
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count; i++)
                {
                    foreach (ThingDef thingDef in FF_Core.AllFireThings)
                    {
                        List<Thing> list = maps[i].listerThings.ThingsOfDef(thingDef);
                        for (int j = 0; j < list.Count; j++)
                        {
                            Thing thing = list[j];
                            if (maps[i].areaManager.Home[thing.Position] && !thing.Position.Fogged(thing.Map))
                            {
                                firesInHomeAreaResult.Add(thing);
                                break;
                            }
                        }
                    }
                    return firesInHomeAreaResult;
                }
                return null;
            }
        }

        public Alert_AnyFireInHomeArea()
        {
            defaultLabel = "AnyFireInHomeArea".Translate();
        }

        public override TaggedString GetExplanation()
        {
            sb.Length = 0;
            foreach (Thing item in firesInHomeAreaResult)
            {
                string ad = item.def.GetModExtension<FireDefExtension>()?.FireAdjective;
                if (ad != null)
                {
                    sb.AppendLine("  - " + ad + " fire");
                }
                else
                {
                    sb.AppendLine("  - Fire");
                }
            }
            return "AnyFireInHomeAreaDesc".Translate(sb.ToString().TrimEndNewlines());
        }

        public override AlertReport GetReport()
        {
            return AlertReport.CulpritsAre(FiresInHomeArea);
        }
    }
}
