using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Lit Psyche si disponible, sinon les traits vanilla. Valeurs entre -1 et 1.
    public static class PersonalityReader
    {
        private const float MinFactor = 0.15f;
        private const float MaxFactor = 3f;

        public static float Channel(Pawn pawn, PersonalityChannel ch)
        {
            if (pawn == null) return 0f;
            if (TraumaBridge.TryReadPersonality(pawn, PsycheDefName(ch), out float v))
                return Mathf.Clamp(v, -1f, 1f);
            return VanillaProxy(pawn, ch);
        }

        public static float DriveBias(Pawn pawn, DriveDef drive)
        {
            if (drive?.personalityAffinities == null || drive.personalityAffinities.Count == 0) return 1f;
            float bias = 1f;
            foreach (PersonalityAffinity aff in drive.personalityAffinities)
            {
                float v = Channel(pawn, aff.channel);
                bias *= Mathf.Clamp(1f + aff.weight * v, MinFactor, MaxFactor);
            }
            return bias;
        }

        private static string PsycheDefName(PersonalityChannel ch)
        {
            switch (ch)
            {
                case PersonalityChannel.Empathy: return "Psyche_Node_Compassion";
                case PersonalityChannel.Temperament: return "Psyche_Node_Irritability";
                case PersonalityChannel.Resilience: return "Psyche_Node_ShockResistance";
                case PersonalityChannel.Sociability: return "Psyche_Facet_Sociability";
                case PersonalityChannel.Optimism: return "Psyche_Node_Optimism";
                case PersonalityChannel.Ambition: return "Psyche_Node_Ambition";
                default: return "Psyche_Node_Honesty";
            }
        }

        private static float VanillaProxy(Pawn p, PersonalityChannel ch)
        {
            if (p?.story?.traits == null) return 0f;
            switch (ch)
            {
                case PersonalityChannel.Empathy:
                {
                    float e = 0f;
                    if (Has(p, "Kind")) e += 0.5f;
                    if (Has(p, "Psychopath")) e -= 0.8f;
                    if (Has(p, "Bloodlust")) e -= 0.5f;
                    if (Has(p, "Cannibal")) e -= 0.35f;
                    return Clamp(e);
                }
                case PersonalityChannel.Temperament:
                {
                    float t = 0f;
                    if (Has(p, "Bloodlust")) t += 0.3f;
                    if (Has(p, "Abrasive")) t += 0.2f;
                    t -= Sign(Deg(p, "Nerves")) * 0.2f;
                    return Clamp(t);
                }
                case PersonalityChannel.Resilience:
                {
                    float r = 0f;
                    if (Has(p, "Tough")) r += 0.4f;
                    if (Has(p, "Wimp")) r -= 0.4f;
                    r += Sign(Deg(p, "Nerves")) * 0.25f;
                    return Clamp(r);
                }
                case PersonalityChannel.Sociability:
                {
                    float s = 0f;
                    if (Has(p, "Kind")) s += 0.2f;
                    if (Has(p, "Abrasive")) s -= 0.3f;
                    if (Has(p, "Psychopath")) s -= 0.2f;
                    if (Has(p, "Recluse")) s -= 0.5f;
                    return Clamp(s);
                }
                case PersonalityChannel.Optimism:
                    return Clamp(Deg(p, "NaturalMood") * 0.4f);
                case PersonalityChannel.Ambition:
                {
                    float a = Deg(p, "Industriousness") * 0.3f;
                    if (Has(p, "Greedy")) a += 0.4f;
                    return Clamp(a);
                }
                default:
                {
                    float h = 0f;
                    if (Has(p, "Psychopath")) h -= 0.3f;
                    if (Has(p, "Abrasive")) h += 0.2f;
                    return Clamp(h);
                }
            }
        }

        private static bool Has(Pawn p, string defName)
        {
            TraitDef d = DefDatabase<TraitDef>.GetNamedSilentFail(defName);
            return d != null && p.story.traits.HasTrait(d);
        }

        private static int Deg(Pawn p, string defName)
        {
            TraitDef d = DefDatabase<TraitDef>.GetNamedSilentFail(defName);
            return d != null ? p.story.traits.DegreeOfTrait(d) : 0;
        }

        private static int Sign(int v) => v > 0 ? 1 : (v < 0 ? -1 : 0);

        private static float Clamp(float v) => Mathf.Clamp(v, -1f, 1f);
    }
}
