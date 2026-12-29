using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;
using HarmonyLib;

namespace Crewmate
{
    [HarmonyPatch]
    public static class VisorWoundPatch
    {
        private static CrewmateWoundDrawer woundDrawer = new CrewmateWoundDrawer(null);

        [HarmonyPatch(typeof(PawnOverlayDrawer), "RenderPawnOverlay")]
        public static bool Prefix(PawnOverlayDrawer __instance, Matrix4x4 matrix, Mesh bodyMesh, PawnOverlayDrawer.OverlayLayer layer, PawnDrawParms parms, bool? overApparel = null)
        {
            Crewmate.Debug("PREFIX of PawnOverlayDrawer.RenderPawnOverlay");

            try
            {
                // Only apply the prefix if drawing wounds on a crewmate
                if (!(__instance is PawnWoundDrawer) || !Crewmate.isCrewmate(parms.pawn)) return true;

                woundDrawer.setPawn(parms.pawn);
                woundDrawer.RenderPawnOverlay(matrix, bodyMesh, layer, parms, overApparel);

            }
            catch (Exception e)
            {
                throw e;
            }

            return false;
        }
    }

    public class CrewmateWoundDrawer : PawnWoundDrawer
    {
        private readonly List<BodyTypeDef.WoundAnchor> tmpAnchors = new List<BodyTypeDef.WoundAnchor>();
        private static Color OldWoundColor = new Color(0.3f, 0.3f, 0f, 1f);
        private static Vector3 VecOneFlipped = new Vector3(-1f, 1f, 1f);
        public CrewmateWoundDrawer(Pawn pawn) : base(pawn) { }

        public void setPawn(Pawn pawn)
        {
            base.pawn = pawn;
        }

        protected override void WriteCache(CacheKey key, PawnDrawParms parms, List<DrawCall> writeTarget)
        {
            Rot4 pawnRot = key.pawnRot;
            Mesh bodyMesh = key.bodyMesh;
            OverlayLayer layer = key.layer;
            Graphic graphic = layer == OverlayLayer.Body
                ? pawn.Drawer.renderer.BodyGraphic
                : pawn.Drawer.renderer.HeadGraphic;

            List<Hediff_MissingPart> missingPartsCommonAncestors = pawn.health.hediffSet.GetMissingPartsCommonAncestors();

            foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
            {
                if (hediff.Part == null
                || !hediff.Visible
                || !hediff.def.displayWound
                || (hediff is Hediff_MissingPart && !missingPartsCommonAncestors.Contains(hediff))) continue;

                // Check if wound is blocked by clothing
                if (hediff is Hediff_AddedPart && pawn.apparel != null)
                {
                    bool woundBlocked = false;
                    foreach (Apparel item in pawn.apparel.WornApparel)
                    {
                        if (item.def.apparel.blocksAddedPartWoundGraphics && item.def.apparel.CoversBodyPart(hediff.Part))
                        {
                            woundBlocked = true;
                            break;
                        }
                    }

                    if (woundBlocked) continue; // Go to next hediff
                }

                float range = 0f;
                string text = null;
                Vector3 anchorOffset = Vector3.zero;

                if (pawn.story?.bodyType?.woundAnchors != null)
                {
                    tmpAnchors.AddRange(PawnDrawUtility.FindAnchors(pawn, hediff.Part));
                    if (tmpAnchors.Count > 0)
                    {
                        for (int num = tmpAnchors.Count - 1; num >= 0; num--)
                        {
                            if (tmpAnchors[num].layer != layer || !PawnDrawUtility.AnchorUsable(pawn, tmpAnchors[num], pawnRot))
                            {
                                tmpAnchors.RemoveAt(num);
                            }
                        }
                        if (tmpAnchors.Count == 0)
                        {
                            continue;
                        }
                        BodyTypeDef.WoundAnchor woundAnchor = tmpAnchors.RandomElement();
                        PawnDrawUtility.CalcAnchorData(pawn, woundAnchor, pawnRot, out anchorOffset, out range);
                        range = hediff.def.woundAnchorRange ?? range;
                        text = woundAnchor.tag;
                    }
                    tmpAnchors.Clear();
                }
                else
                {
                    GetDefaultAnchor(bodyMesh, out anchorOffset, out range);
                }

                Rand.PushState(pawn.thingIDNumber * Rand.Int * pawnRot.AsInt); // NOTE: Could cause a problem

                // Resolve wound texture and try draw it
                try
                {
                    // Get wound graphic
                    FleshTypeDef.ResolvedWound resolvedWound = pawn.RaceProps.FleshType.ChooseWoundOverlay(hediff);

                    // If cannot resolve wound, go to next hediff
                    if (resolvedWound == null || (!resolvedWound.wound.displayPermanent && hediff is Hediff_Injury hd && hd.IsPermanent())) continue;

                    Vector3 val = resolvedWound.wound.drawOffsetSouth;

                    if (pawnRot.IsHorizontal)
                    {
                        val = resolvedWound.wound.drawOffsetEastWest.ScaledBy((pawnRot == Rot4.East)
                            ? Vector3.one
                            : VecOneFlipped
                        );
                    }

                    Vector4? maskTexOffset = null;
                    Vector4? maskTexScale = null;
                    bool flip;
                    Material material = resolvedWound.GetMaterial(pawnRot, out flip);

                    if (resolvedWound.wound.flipOnWoundAnchorTag != null
                        && resolvedWound.wound.flipOnWoundAnchorTag == text
                        && resolvedWound.wound.flipOnRotation == pawnRot) flip = !flip;

                    // MOST IMPORTANT LINE: DONT ROTATE THE VISOR!!!
                    Vector3 translation = anchorOffset + val;

                    Quaternion rotation = hediff.Part.def.defName == "Crewmate_Visor"
                        ? Quaternion.AngleAxis(0, Vector3.up)
                        : Quaternion.AngleAxis(Rand.Range(0, 360), Vector3.up);

                    Vector3 scale = Vector3.one * resolvedWound.wound.scale;

                    Matrix4x4 matrix = Matrix4x4.TRS(translation, rotation, scale);
                    Mesh overlayMesh = MeshPool.GridPlane(Vector2.one * 0.25f, flip);

                    Color? colorOverride = null;

                    if (resolvedWound.wound.tintWithSkinColor && pawn.story != null) colorOverride = pawn.story.SkinColor;

                    if (pawn.Corpse != null && pawn.Corpse.GetRotStage() == RotStage.Rotting) colorOverride = OldWoundColor;

                    if (pawn.IsMutant && pawn.mutant.Def.woundColor.HasValue) colorOverride = pawn.mutant.Def.woundColor;

                    writeTarget.Add(new DrawCall
                    {
                        overlayMat = material,
                        matrix = matrix,
                        overlayMesh = overlayMesh,
                        displayOverApparel = resolvedWound.wound.displayOverApparel,
                        colorOverride = colorOverride,
                        maskTexScale = maskTexScale,
                        maskTexOffset = maskTexOffset
                    });

                }
                finally
                {
                    Rand.PopState();
                }
            }
        }

        private void GetDefaultAnchor(Mesh bodyMesh, out Vector3 anchorOffset, out float range)
        {
            Bounds bounds = bodyMesh.bounds;
            anchorOffset = bounds.center;
            float x = bounds.extents.x;
            range = Mathf.Min(x, bounds.extents.z) / 2f;
        }
    }
}