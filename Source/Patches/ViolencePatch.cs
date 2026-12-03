using Verse;
using HarmonyLib;
using System.Collections.Generic;

namespace Crewmate
{
    public class ViolenceOverride : DefModExtension
    {
        /// <summary>
        /// Set a pawn to always be capable of violence, even where their backstory or genes disable it
        /// </summary>
        public bool overrideIncapableViolence = false;

    }

    /// <summary>
    /// Allow Impostors to always be capable of violence. 
    /// Applied via a gene with the ViolenceOverride extension
    /// </summary>
    [HarmonyPatch]
    public class ViolencePatch
    {
        /// <summary>
        /// Remove violent worktypes from the DisabledWorkTypes list, 
        /// if the Pawn has a gene that forces them to be capable of violence
        /// </summary>
        /// <param name="__result">List of WorkTypeDefs the pawn is incapable of</param>
        [HarmonyPatch(typeof(Pawn), "GetDisabledWorkTypes")]
        public static void Postfix(Pawn __instance, ref List<WorkTypeDef> __result)
        {
            if (!ModsConfig.BiotechActive) return; // Just do the normal method
            if (__instance.genes == null) return;

            bool overriden = overrideIncapableViolence(__instance);

            if (overriden)
            {
                __result.Remove(RimWorld.WorkTypeDefOf.Hunting);
            }
        }

        /// <summary>
        /// Each bit in CombinedDisabledWorkTags represents a Work Tag that the Pawn cannot do.
        /// If the pawn has a gene that forces them to be capable of violence, flip the Violence Work Tag bit
        /// </summary>
        [HarmonyPatch(typeof(Pawn), "CombinedDisabledWorkTags", MethodType.Getter)]
        public static void Postfix(Pawn __instance, ref WorkTags __result)
        {
            if (overrideIncapableViolence(__instance))
            {
                __result &= ~WorkTags.Violent; // Turn off the Violent WorkTag bit
            }
        }

        /// <returns>True if the pawn should always be capable of violence</returns>
        private static bool overrideIncapableViolence(Pawn pawn)
        {
            if (!ModsConfig.BiotechActive) return false; // Just do the normal method
            if (pawn.genes == null) return false;

            foreach (Gene gene in pawn.genes?.GenesListForReading)
            {
                if (!gene.def.HasModExtension<ViolenceOverride>()) continue;

                return gene.def.GetModExtension<ViolenceOverride>().overrideIncapableViolence;
            }

            return false;
        }
    }
}