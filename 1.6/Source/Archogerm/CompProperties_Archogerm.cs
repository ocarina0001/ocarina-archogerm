using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace Archogerm
{
    public class CompProperties_Archogerm : CompProperties
    {
        public HediffDef extractionHediff;
        public HediffDef implantationHediff;
        public int extractionDurationTicks = 300;
        public int implantationDurationTicks = 500;
        public CompProperties_Archogerm()
        {
            compClass = typeof(CompArchogerm);
        }
        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (string error in base.ConfigErrors(parentDef))
                yield return error;
            if (extractionHediff == null)
                yield return "extractionHediff not set in CompProperties_Archogerm for " + parentDef.defName;
            if (implantationHediff == null)
                yield return "implantationHediff not set in CompProperties_Archogerm for " + parentDef.defName;
        }
    }
}