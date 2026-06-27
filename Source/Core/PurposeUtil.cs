using Verse;

namespace PurposeOfTheRim
{
    public static class PurposeUtil
    {
        // "A nous" : colon ou prisonnier de la colonie (peu importe la presence). Sert au
        // nettoyage : tout ce qui n'est pas a nous est purge de la memoire.
        public static bool IsOurs(Pawn p)
            => p?.RaceProps != null && p.RaceProps.Humanlike && p.RaceProps.IsFlesh
               && (p.IsColonist || p.IsPrisonerOfColony);

        // "Suivi" : a nous ET present sur une map. Seuls les suivis sont traites (assignation,
        // lettres, comportements). Exclut les pawns hors map (monde, quetes, caravanes) : on
        // ne declenche jamais sur quelqu'un qu'on ne peut pas localiser.
        public static bool IsTracked(Pawn p) => IsOurs(p) && p.Spawned;

        public static PawnPurpose GetOrAssign(Pawn p)
        {
            var comp = GameComponent_PurposeTracker.Get();
            if (comp == null || p == null) return null;

            var pp = comp.Get(p);
            if (pp != null) return pp;
            if (!IsTracked(p)) return null;

            pp = PurposeGenerator.Generate(p);
            if (pp != null) comp.Set(p, pp);
            return pp;
        }
    }
}
