using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace Crewmate
{
    public class PawnRenderNodeWorker_Visor : PawnRenderNodeWorker_FlipWhenCrawling
    {
       	public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            List<Hediff> missingParts = parms.pawn.health.hediffSet.hediffs.Where(h => h.def == RimWorld.HediffDefOf.MissingBodyPart).ToList<Hediff>();

            foreach(Hediff hediff in missingParts)
            {
                if(hediff.Part.def.defName == "Crewmate_Visor") return false;                
            }

            return base.CanDrawNow(node, parms);
        }
    }
}