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
        private static List<string> xenotypeDefNames = new List<string>() {"Crewmate", "Impostor"};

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
        /// Check if the given pawn is a Crewmate. Also includes Impostors as they spawn with the Crewmate body type
        /// </summary>
        /// <param name="pawn">Pawn to check</param>
        /// <returns>True if the pawn is a Crewmate</returns>
        public static bool isCrewmate(Pawn pawn)
        {
            XenotypeDef xenotype = pawn.genes?.Xenotype;

            if (!ModsConfig.BiotechActive || xenotype == null)
            {
                Crewmate.Debug("Biotech inactive or xenotype is null. Skipping PREFIX of PawnGenerator.GeneratePawn");
                return false;
            }

            if (!xenotypeDefNames.Contains(xenotype.defName))
            {
                Crewmate.Debug($"Naming patch does not apply to this xenotype ({xenotype.defName}). Skipping PREFIX of PawnGenerator.GeneratePawn");
                return false;
            }

            return true;
        }
    }
}