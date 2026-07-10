using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Source unique de verite pour la personnalite d'un pawn, vue par Purpose.
    //   1. Si Trauma est present : on lit sa psyche reelle (nodes/facettes de l'API
    //      Psyche v2), par reflexion via TraumaBridge. Cette psyche DERIVE avec le vecu,
    //      donc la coherence reste vivante (un predateur devenu compatissant cesse
    //      d'agir sur sa pulsion).
    //   2. Sinon : repli sur une approximation tiree des traits vanilla, pour que Purpose
    //      reste coherent en standalone (un Psychopathe ne tombe pas Soigneur sans Trauma).
    // Toutes les valeurs sont normalisees -1..+1.
    public static class PersonalityReader
    {
        // Bornes du multiplicateur de tirage : on biaise fort sans jamais exclure dur ni
        // exploser le poids (un pawn neutre garde de la variete, un trait marque oriente net).
        private const float MinFactor = 0.15f;
        private const float MaxFactor = 3f;

        // Lit un canal de personnalite pour un pawn. Trauma d'abord, traits vanilla en repli.
        public static float Channel(Pawn pawn, PersonalityChannel ch)
        {
            if (pawn == null) return 0f;
            if (TraumaBridge.TryReadPersonality(pawn, PsycheDefName(ch), out float v))
                return Mathf.Clamp(v, -1f, 1f);
            return VanillaProxy(pawn, ch);
        }

        // Multiplicateur de poids du drive selon ses affinites et la personnalite du pawn.
        // Neutre (1f) si le drive ne declare aucune affinite ou si rien n'est lisible.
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

        // Def Psyche (v2) correspondant a chaque canal. Nodes en priorite (la couche
        // que tout lit) ; Sociability n'a pas de node dedie cote Trauma, on lit la
        // facette directement (meme semantique Solitaire <-> Sociable).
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

        // Approximation depuis les traits vanilla (memes signes que le seeder de Trauma,
        // pour que les deux sources soient d'accord). Tous resolus en silent-fail.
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
                    t -= Sign(Deg(p, "Nerves")) * 0.2f; // nerveux/volatile => plus volcanique
                    return Clamp(t);
                }
                case PersonalityChannel.Resilience:
                {
                    float r = 0f;
                    if (Has(p, "Tough")) r += 0.4f;
                    if (Has(p, "Wimp")) r -= 0.4f;
                    r += Sign(Deg(p, "Nerves")) * 0.25f; // sang-froid => plus endurci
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
                default: // Honesty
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
