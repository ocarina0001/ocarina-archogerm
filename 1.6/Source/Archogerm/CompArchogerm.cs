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
    public class CompArchogerm : ThingComp
    {
        public XenotypeDef storedXenotypeDef;
        public CustomXenotype storedCustomXenotype;
        public bool HasStoredXenotype => storedXenotypeDef != null || storedCustomXenotype != null;
        public CompProperties_Archogerm Props => (CompProperties_Archogerm)props;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Defs.Look(ref storedXenotypeDef, "storedXenotypeDef");
            Scribe_Deep.Look(ref storedCustomXenotype, "storedCustomXenotype");
        }

        public string StoredXenotypeLabel => storedXenotypeDef?.label ?? storedCustomXenotype?.name ?? "OCARINA_None".Translate();

        public override string CompInspectStringExtra()
        {
            return "OCARINA_ArchogermStoredXenotype".Translate(StoredXenotypeLabel);
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Map == null)
                yield break;
            if (!HasStoredXenotype)
            {
                yield return new Command_Action
                {
                    defaultLabel = "OCARINA_ExtractXenotype".Translate(),
                    defaultDesc = "OCARINA_ExtractXenotypeDesc".Translate(),
                    icon = ContentFinder<Texture2D>.Get("Things/Item/Special/Archogerm"),
                    action = StartTargetingForExtract
                };
            }
            else
            {
                yield return new Command_Action
                {
                    defaultLabel = "OCARINA_ImplantXenotype".Translate(),
                    defaultDesc = "OCARINA_ImplantXenotypeDesc".Translate(),
                    icon = ContentFinder<Texture2D>.Get("Things/Item/Special/Archogerm"),
                    action = StartTargetingForImplant
                };
            }
        }

        private void StartTargetingForExtract()
        {
            Find.Targeter.BeginTargeting(GetTargetingParameters(), (LocalTargetInfo target) => TryStartExtractJob(target.Pawn));
        }

        private void StartTargetingForImplant()
        {
            Find.Targeter.BeginTargeting(GetTargetingParameters(), (LocalTargetInfo target) => TryStartImplantJob(target.Pawn));
        }

        private TargetingParameters GetTargetingParameters()
        {
            return new TargetingParameters
            {
                canTargetPawns = true,
                canTargetBuildings = false,
                canTargetItems = false,
                mapObjectTargetsMustBeAutoAttackable = false,
                validator = (TargetInfo x) =>
                {
                    Pawn p = x.Thing as Pawn;
                    return p != null && ValidPawnForOperation(p);
                }
            };
        }

        private bool ValidPawnForOperation(Pawn pawn)
        {
            if (pawn?.genes == null) return false;
            if (pawn.IsQuestLodger()) return false;
            return true;
        }

        private void TryStartExtractJob(Pawn donor)
        {
            if (donor == null) return;
            if (!ValidPawnForOperation(donor)) return;
            HediffDef extractionHediff = Props.extractionHediff;
            if (donor.health.hediffSet.HasHediff(extractionHediff))
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("OCARINA_ExtractAgainWarning".Translate(donor.LabelShort), () => StartExtractJob(donor), true));
            else
                StartExtractJob(donor);
        }

        private void StartExtractJob(Pawn donor)
        {
            Job job = JobMaker.MakeJob(VariousDefOf.OCARINA_ArchogermExtract, parent, donor);
            donor.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }

        private void TryStartImplantJob(Pawn recipient)
        {
            if (recipient == null) return;
            if (!ValidPawnForOperation(recipient)) return;
            if (recipient.HostileTo(Faction.OfPlayer) && !recipient.Downed)
            {
                Messages.Message("OCARINA_CannotImplantResisting".Translate(), recipient, MessageTypeDefOf.RejectInput, false);
                return;
            }
            StartImplantJob(recipient);
        }

        private void StartImplantJob(Pawn recipient)
        {
            if (recipient == null || recipient.genes == null)
                return;
            if (HasStoredXenotype)
            {
                bool same = (storedXenotypeDef != null && recipient.genes.Xenotype == storedXenotypeDef) || (storedCustomXenotype != null && recipient.genes.CustomXenotype == storedCustomXenotype);
                if (same)
                {
                    Messages.Message("Pawn is already of that xenotype", recipient, MessageTypeDefOf.RejectInput, false);
                    return;
                }
            }
            Job job = JobMaker.MakeJob(VariousDefOf.OCARINA_ArchogermImplant, parent, recipient);
            recipient.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }
        public int ExtractionDurationTicks => Props.extractionDurationTicks;
        public int ImplantationDurationTicks => Props.implantationDurationTicks;
    }
}
