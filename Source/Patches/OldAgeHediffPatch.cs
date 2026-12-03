using System;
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

    [HarmonyPatch]
    class OldAgeHediffPatch
    {
        private static List<string> applicableXenotypes = new List<string>() {"Crewmate", "Impostor"};
        private static List<HediffDef> disallowedHediffs = new List<HediffDef>() { HediffDefOf.BadBack, HediffDefOf.Cataract };

        [HarmonyPatch(typeof(HediffGiver), nameof(HediffGiver.TryApply))]
        public static bool Prefix(Pawn pawn, HediffGiver __instance, ref bool __result)
        {
            if (!ModsConfig.BiotechActive) return false; // Just do the normal method
            if (pawn.genes == null) return false;

            if (disallowedHediffs.Contains(__instance.hediff) && applicableXenotypes.Contains(pawn.genes.Xenotype.defName))
            {
                __result = false; // Cannot apply these hediffs
                return true; // Skip original method
            }

            return false;
        }
    }


}