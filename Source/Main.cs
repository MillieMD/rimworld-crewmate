using Verse;
using HarmonyLib;
using Multiplayer.API;
using System.Diagnostics;

namespace Crewmate
{
    [StaticConstructorOnStartup]
    public static class Crewmate
    {
        static Crewmate()
        {
            var harmony = new Harmony("serprentino.amongus");
            harmony.PatchAll();

            Debug("[Crewmate] Harmony patches initialised");

            // Multiplayer patches start here!
            if(!MP.enabled) return;

            MP.RegisterAll();

            Debug("[Crewmate] Multiplayer methods registered");
        }

        /// <summary>
        /// Print message to RimWorld debug console. Only works if the DEBUG flag is set. 
        /// </summary>
        [Conditional("DEBUG")]
        public static void Debug(string message)
        {
            Log.Message(message);
        }
    }
}