using System;
using Verse;
using RimWorld;
using HarmonyLib;

namespace Crewmate
{
    public class GuestStatusExtension : DefModExtension
    {
        /// <summary>
        /// The initial GuestStatus of a pawn in the faction they are spawned in
        /// </summary>
        public GuestStatus guestStatus;
    }

    /// <summary>
    /// Patch to allow Crewmate slaves to be found in Impostor settlements. 
    /// Applies in the PawnKindDef using a GuestStatusExtension
    /// </summary>
    [HarmonyPatch]
    public class GuestStatusPatch
    {
        /// <summary>
        /// Allow a PawnKindDef to specify the GuestStatus of a pawn in the faction they are spawned for
        /// </summary>
        [HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new Type[] { typeof(PawnGenerationRequest) })]
        public static void Postfix(ref PawnGenerationRequest request, ref Pawn __result)
        {

            Crewmate.Debug("POSTFIX of PawnGenerationRequest");

            if (!request.KindDef.HasModExtension<GuestStatusExtension>()) return;

            Crewmate.Debug("Guest status extension identified");

            GuestStatusExtension extension = request.KindDef.GetModExtension<GuestStatusExtension>();

            __result.guest.SetGuestStatus(request.Faction, extension.guestStatus);

            Crewmate.Debug($"Guest status (extension): {extension.guestStatus}");
            Crewmate.Debug($"Guest status (pawn): {__result.guest.GuestStatus}");

        }
    }

}