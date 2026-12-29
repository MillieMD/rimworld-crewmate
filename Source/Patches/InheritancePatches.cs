using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;
using HarmonyLib;

namespace Crewmate
{
    /// <summary> 
    /// Additional settings for inheritance. 
    /// </summary>
    public class InheritanceSettings : DefModExtension
    {
        /// <summary>
        /// Forces 100% inheritance rate of gene is an active gene of atleast one parent, otherwise do not inherit at all
        /// </summary>
        public bool forceActiveInheritance = false;

    }

    /// <summary>
    /// Prevent exponential inheritance of Crewmate lobby genes
    /// </summary>
    [HarmonyPatch]
    class InheritancePatches
    {
        /// <summary>
        /// Where forceActiveInheritance is active, guarantee a gene is passed down if it is active on at least one parent.
        /// </summary>
        [HarmonyPatch(typeof(PregnancyUtility), "GetInheritedGenes", new Type[] { typeof(Pawn), typeof(Pawn), typeof(bool) }, new ArgumentType[] { ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Out })]
        public static bool Prefix(Pawn father, Pawn mother, out bool success, ref List<GeneDef> __result)
        {
            Crewmate.Debug("PREFIX: PregnancyUtility.GetInheritedGenes beginning...");

            List<GeneDef> tmpGenes = new List<GeneDef>();
            List<GeneDef> tmpGenesShuffled = new List<GeneDef>();
            Dictionary<GeneDef, float> tmpGeneChances = new Dictionary<GeneDef, float>();

            if (father?.genes != null)
            {
                // Add all father non-melanin && non archite genes with 0.5 chance to inherit
                foreach (Gene endogene in father.genes.Endogenes)
                {
                    if (endogene.def.endogeneCategory != EndogeneCategory.Melanin && endogene.def.biostatArc <= 0)
                    {
                        tmpGeneChances.SetOrAdd(endogene.def, 0.5f);
                        if (!tmpGenesShuffled.Contains(endogene.def))
                        {
                            tmpGenesShuffled.Add(endogene.def);
                        }
                    }
                }
            }
            if (mother?.genes != null)
            {
                foreach (Gene endogene2 in mother.genes.Endogenes)
                {

                    if (endogene2.def.endogeneCategory != EndogeneCategory.Melanin && endogene2.def.biostatArc <= 0)
                    {
                        // add gene to gene shuffled if not already present
                        if (!tmpGenesShuffled.Contains(endogene2.def))
                        {
                            tmpGenesShuffled.Add(endogene2.def);
                        }

                        // if gene has already been inherited from father - 100% inherit chance, else 50%
                        if (tmpGeneChances.ContainsKey(endogene2.def))
                        {
                            tmpGeneChances[endogene2.def] = 1f;
                        }
                        else
                        {
                            tmpGeneChances.Add(endogene2.def, 0.5f);
                        }
                    }
                }
            }

            // tmpGeneChances is currently full list of mother and father genes
            int geneCount = tmpGeneChances.Count;
            Dictionary<GeneDef, float>.KeyCollection keys = tmpGeneChances.Keys;

            for (int i = 0; i < geneCount; i++)
            {

                GeneDef gene = keys.ElementAt(i);

                if (!gene.HasModExtension<InheritanceSettings>())
                {
                    continue;
                }

                bool forced = gene.GetModExtension<InheritanceSettings>().forceActiveInheritance;

                if (!forced)
                {
                    continue;
                }

                bool isActive = mother.genes.HasActiveGene(gene) || father.genes.HasActiveGene(gene);

                if (isActive)
                {
                    tmpGeneChances.SetOrAdd(gene, 1f);
                }
                else
                {
                    tmpGeneChances.SetOrAdd(gene, 0f);
                }

            }


            foreach (KeyValuePair<GeneDef, float> pair in tmpGeneChances)
            {
                Crewmate.Debug($"Gene: {pair.Key.defName} has a {pair.Value} chance of being added");
            }

            int num = 0;
            // attempt 50 times to create a gene set that the pawn can afford (complexity/met)
            do
            {
                tmpGenes.Clear();
                tmpGenesShuffled.Shuffle();
                foreach (GeneDef item in tmpGenesShuffled)
                {
                    // gene wins coins toss using tempgenechances
                    if (!tmpGenes.Contains(item) && Rand.Chance(tmpGeneChances[item]))
                    {
                        tmpGenes.Add(item);
                    }
                }
                tmpGenes.RemoveAll((GeneDef x) => x.prerequisite != null && !tmpGenes.Contains(x.prerequisite));
                int val = tmpGenes.NonOverriddenGenes(xenogene: false).Sum((GeneDef x) => x.biostatMet);

                bool inBiostatRange = IntUtils.ValueInRange(val, GeneTuning.BiostatRange.min, GeneTuning.BiostatRange.max);

                if (inBiostatRange)
                {
                    break;
                }
                num++;
            }
            while (num < 50);
            success = num < 50;
            if (PawnSkinColors.SkinColorsFromParents(father, mother).TryRandomElement(out var result))
            {
                tmpGenes.Add(result);
            }
            if (!tmpGenes.Any((GeneDef x) => x.endogeneCategory == EndogeneCategory.HairColor))
            {
                GeneDef geneDef = father?.genes?.GetFirstEndogeneByCategory(EndogeneCategory.HairColor);
                GeneDef geneDef2 = mother?.genes?.GetFirstEndogeneByCategory(EndogeneCategory.HairColor);
                GeneDef result2;
                if (geneDef != null && geneDef2 == null)
                {
                    tmpGenes.Add(geneDef);
                }
                else if (geneDef2 != null && geneDef == null)
                {
                    tmpGenes.Add(geneDef2);
                }
                else if (geneDef != null && geneDef2 != null)
                {
                    tmpGenes.Add(Rand.Bool ? geneDef2 : geneDef);
                }
                else if (DefDatabase<GeneDef>.AllDefs.Where((GeneDef x) => x.endogeneCategory == EndogeneCategory.HairColor).TryRandomElementByWeight((GeneDef x) => x.selectionWeight, out result2))
                {
                    tmpGenes.Add(result2);
                }
            }
            if (!tmpGenes.Contains(RimWorld.GeneDefOf.Inbred) && Rand.Value < PregnancyUtility.InbredChanceFromParents(mother, father, out var _))
            {
                tmpGenes.Add(RimWorld.GeneDefOf.Inbred);
            }

            Crewmate.Debug($"{tmpGenes.Count()} genes passed on");
            Crewmate.Debug("Inherited gene list:");
            foreach (GeneDef gene in tmpGenes)
            {
                Crewmate.Debug(gene.defName);
            }

            Crewmate.Debug("PREFIX: PregnancyUtility.GetInheritedGenes finishing...");
            

            __result = tmpGenes;
            return false;
        }
    }
}