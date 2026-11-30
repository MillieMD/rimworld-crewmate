using System;
using Verse;
using RimWorld;
using HarmonyLib;

namespace Crewmate
{
    public class GuestStatusExtension : DefModExtension
    {
        public GuestStatus guestStatus;
    }

    [HarmonyPatch]
    public class GuestStatusPatch
    {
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