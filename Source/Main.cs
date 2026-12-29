using Verse;
using RimWorld;
using HarmonyLib;
using Multiplayer.API;
using System.Diagnostics;
using System.Collections.Generic;

namespace Crewmate
{
    [StaticConstructorOnStartup]
    public static class Crewmate
    {
        static Crewmate()
        {
            var harmony = new Harmony("serprentino.amongus");
            harmony.PatchAll();

            Debug("Harmony patches initialised");

            // Multiplayer patches start here!
            if(!MP.enabled) return;

            MP.RegisterAll();

            Debug("Multiplayer methods registered");
        }

        /// <summary>
        /// Print message to RimWorld debug console. Only works if the DEBUG flag is set. 
        /// </summary>
        [Conditional("DEBUG")]
        public static void Debug(string message)
        {
            Log.Message($"[Among the Rim] {message}");
        }

        /// <summary>
        /// Check if the given pawn has a Crewmate Body i.e. has a Visor, has a Cuttlebone
        /// </summary>
        public static bool isCrewmate(Pawn pawn)
        {
            if (!ModsConfig.BiotechActive || pawn.genes == null) return false;
            if(!pawn.genes.GenesListForReading.Any(x => x.def == GeneDefOf.Gene_Crewmate_Body)) return false;

            return true;
        }
    }

    [DefOf]
    public static class GeneDefOf
    {
        public static GeneDef Gene_Crewmate_Body;
    }
}