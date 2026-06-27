using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn possede un lit dans une chambre (role Bedroom).
    public class ObjectiveWorker_OwnBedroom : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            var bed = pawn?.ownership?.OwnedBed;
            if (bed == null) return false;
            var room = bed.GetRoom();
            return room != null && room.Role == RoomRoleDefOf.Bedroom;
        }
    }
}
