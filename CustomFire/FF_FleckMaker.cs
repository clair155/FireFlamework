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
    public static class FF_FleckMaker
    {
        public static void ThrowSmoke(Vector3 loc, Map map, float size, FleckDef fleckDef)
        {
            if (loc.ShouldSpawnMotesAt(map))
            {
                FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, fleckDef, Rand.Range(1.5f, 2.5f) * size);
                dataStatic.rotationRate = Rand.Range(-30f, 30f);
                dataStatic.velocityAngle = Rand.Range(30, 40);
                dataStatic.velocitySpeed = Rand.Range(0.5f, 0.7f);
                map.flecks.CreateFleck(dataStatic);
            }
        }
        public static void ThrowMicroSparks(Vector3 loc, Map map, FleckDef fleckDef)
        {
            if (loc.ShouldSpawnMotesAt(map))
            {
                loc -= new Vector3(0.5f, 0f, 0.5f);
                loc += new Vector3(Rand.Value, 0f, Rand.Value);
                FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, fleckDef, Rand.Range(0.8f, 1.2f));
                dataStatic.rotationRate = Rand.Range(-12f, 12f);
                dataStatic.velocityAngle = Rand.Range(35, 45);
                dataStatic.velocitySpeed = 1.2f;
                map.flecks.CreateFleck(dataStatic);
            }
        }
        public static void ThrowFireGlow(Vector3 c, Map map, float size, FleckDef fleckDef)
        {
            Vector3 vector = c;
            if (vector.ShouldSpawnMotesAt(map))
            {
                vector += size * new Vector3(Rand.Value - 0.5f, 0f, Rand.Value - 0.5f);
                if (vector.InBounds(map))
                {
                    FleckCreationData dataStatic = FleckMaker.GetDataStatic(vector, map, fleckDef, Rand.Range(4f, 6f) * size);
                    dataStatic.rotationRate = Rand.Range(-3f, 3f);
                    dataStatic.velocityAngle = Rand.Range(0, 360);
                    dataStatic.velocitySpeed = 0.12f;
                    map.flecks.CreateFleck(dataStatic);
                }
            }
        }
    }
}
