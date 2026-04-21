using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;

namespace Archogerm
{
    public class JobDriver_ArchogermImplant : JobDriver
    {
        private const TargetIndex ItemInd = TargetIndex.A;
        private const TargetIndex RecipientInd = TargetIndex.B;

        private Thing Archogerm => job.GetTarget(ItemInd).Thing;
        private Pawn Recipient => (Pawn)job.GetTarget(RecipientInd).Thing;
        private CompArchogerm Comp => Archogerm.TryGetComp<CompArchogerm>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(Archogerm, job, 1, -1, null, errorOnFailed) && pawn.Reserve(Recipient, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(ItemInd);
            this.FailOnDespawnedNullOrForbidden(RecipientInd);
            yield return Toils_Goto.GotoThing(ItemInd, PathEndMode.Touch);
            //yield return Toils_Haul.StartCarryThing(ItemInd);
            yield return Toils_Goto.GotoThing(RecipientInd, PathEndMode.Touch);
            Toil doImplant = new Toil
            {
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = Comp.ImplantationDurationTicks
            };
            doImplant.WithProgressBarToilDelay(RecipientInd);
            doImplant.AddFinishAction(delegate
            {
                if (!Comp.HasStoredXenotype) return;
                if (Comp.storedXenotypeDef != null)
                {
                    Recipient.genes.SetXenotype(Comp.storedXenotypeDef);
                }
                else if (Comp.storedCustomXenotype != null)
                {
                    ApplyCustomXenotype(Recipient, Comp.storedCustomXenotype);
                }
                Comp.storedXenotypeDef = null;
                Comp.storedCustomXenotype = null;
                HediffDef hediff = Comp.Props.implantationHediff;
                if (hediff == null)
                {
                    Log.Error("Archogerm implantation hediff is null! Check CompProperties.");
                    return;
                }
                Recipient.health.AddHediff(hediff);
            });
            yield return doImplant;
            //yield return Toils_Haul.DropCarriedThing();
        }
        private static void ApplyCustomXenotype(Pawn pawn, CustomXenotype custom)
        {
            if (pawn.genes == null) return;
            pawn.genes.ClearXenogenes();
            foreach (GeneDef gene in custom.genes)
                pawn.genes.AddGene(gene, false);
            pawn.genes.xenotypeName = custom.name;
        }
    }
}
