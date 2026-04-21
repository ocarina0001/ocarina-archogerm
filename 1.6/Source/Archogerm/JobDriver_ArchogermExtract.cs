using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Verse.AI;

namespace Archogerm
{
    public class JobDriver_ArchogermExtract : JobDriver
    {
        private const TargetIndex ItemInd = TargetIndex.A;
        private const TargetIndex DonorInd = TargetIndex.B;

        private Thing Archogerm => job.GetTarget(ItemInd).Thing;
        private Pawn Donor => (Pawn)job.GetTarget(DonorInd).Thing;
        private CompArchogerm Comp => Archogerm.TryGetComp<CompArchogerm>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(Archogerm, job, 1, -1, null, errorOnFailed) && pawn.Reserve(Donor, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(ItemInd);
            this.FailOnDespawnedNullOrForbidden(DonorInd);
            yield return Toils_Goto.GotoThing(ItemInd, PathEndMode.Touch);
            //yield return Toils_Haul.StartCarryThing(ItemInd);
            yield return Toils_Goto.GotoThing(DonorInd, PathEndMode.Touch);
            Toil doExtract = new Toil
            {
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = Comp.ExtractionDurationTicks
            };
            doExtract.WithProgressBarToilDelay(DonorInd);
            doExtract.initAction = delegate{};
            Pawn donor = Donor;

            doExtract.AddFinishAction(delegate
            {
                if (donor == null || donor.Destroyed) return;
                if (donor.genes != null)
                {
                    Comp.storedXenotypeDef = null;
                    Comp.storedCustomXenotype = null;
                    if (donor.genes.CustomXenotype != null)
                        Comp.storedCustomXenotype = donor.genes.CustomXenotype;
                    else
                        Comp.storedXenotypeDef = donor.genes.Xenotype;
                }
                HediffDef hediff = Comp.Props.extractionHediff;
                if (hediff == null)
                {
                    Log.Error("Archogerm extraction hediff is null! Check CompProperties.");
                    return;
                }
                bool hadHediff = donor.health.hediffSet.HasHediff(hediff);
                donor.health.AddHediff(hediff);
                if (hadHediff && !donor.Dead)
                    donor.Kill(null);
            });
            yield return doExtract;
            //yield return Toils_Haul.DropCarriedThing();
        }
    }
}
