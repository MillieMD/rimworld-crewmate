using System.Collections.Generic;
using Verse;
using RimWorld;
using HarmonyLib;

namespace Crewmate
{
    [DefOf]
    public static class HediffDefOf
    {
        public static HediffDef BadBack;
        public static HediffDef Cataract;
    }

    /// <summary>
    /// Prevent BadBack and Cataract hediffs being applied to Crewmate bodies. 
    /// These hediffs cause an error during pawn generation, but do not prevent generation.
    /// </summary>
    [HarmonyPatch]
    class OldAgeHediffPatch
    {
        /// <summary>
        /// Hediffs that cannot be applied to pawns with a Crewmate body type
        /// </summary>
        private static List<HediffDef> disallowedHediffs = new List<HediffDef>() { HediffDefOf.BadBack, HediffDefOf.Cataract };

        /// <summary>
        /// When HediffGivers checks if a hediff can be applied to the given pawn, 
        /// return false if the pawn is a Crewmate and the hediff is disallowed
        /// </summary>
        /// <param name="__result">True if the hediff can be applied</param>
        /// <returns></returns>
        [HarmonyPatch(typeof(HediffGiver), nameof(HediffGiver.TryApply))]
        public static bool Prefix(Pawn pawn, HediffGiver __instance, ref bool __result)
        {
            if (Crewmate.isCrewmate(pawn) && disallowedHediffs.Contains(__instance.hediff))
            {
                __result = false; // Cannot apply these hediffs
                return true; // Skip original method
            }

            return false; // Continue as normal
        }
    }


}