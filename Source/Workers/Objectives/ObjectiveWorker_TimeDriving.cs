using System;
using System.Reflection;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Vehicle Framework (SmashPhil.VehicleFramework), par reflexion : zero dependance
    // dure, no-op si le mod est absent. Echantillonne a chaque check horaire : si le
    // pawn occupe un poste de pilotage (VehicleRoleHandler dont le role exige le
    // mouvement), state.tally gagne 1 "heure au volant". Accompli a targetCount heures
    // echantillonnees ; targetCount 1 = "a conduit au moins une fois".
    //
    // Detection : un pawn embarque a pour ParentHolder le VehicleRoleHandler lui-meme
    // (proprietaire du ThingOwner). On lit sa propriete publique RequiredForMovement.
    public class ObjectiveWorker_TimeDriving : ObjectiveWorker
    {
        private static bool resolved;
        private static Type handlerType;
        private static PropertyInfo requiredForMovement;

        public override bool CanSampleUnspawned => true;

        public override bool CanAssign(Pawn pawn)
            => pawn != null && RequiredForMovement != null;

        private static PropertyInfo RequiredForMovement
        {
            get
            {
                if (!resolved)
                {
                    handlerType = GenTypes.GetTypeInAnyAssembly("Vehicles.VehicleRoleHandler");
                    requiredForMovement = handlerType?.GetProperty("RequiredForMovement",
                        BindingFlags.Public | BindingFlags.Instance);
                    resolved = true;
                }
                return requiredForMovement;
            }
        }

        public static bool IsDriving(Pawn pawn)
        {
            var prop = RequiredForMovement;
            if (prop == null) return false;
            var holder = pawn?.ParentHolder;
            if (holder == null || !handlerType.IsInstanceOfType(holder)) return false;
            try
            {
                return prop.GetValue(holder) is bool b && b;
            }
            catch (Exception e)
            {
                // Echec ferme : un getter Vehicle Framework qui leve ne doit pas casser le
                // moteur horaire (ce worker est aussi echantillonne hors map).
                Log.WarningOnce("[Purpose of the Rim] Vehicle Framework driving check failed: "
                    + e.Message, 0x5D41E7);
                return false;
            }
        }

        public override void SampleTick(Pawn pawn, ObjectiveState state)
        {
            if (IsDriving(pawn)) state.tally++;
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => state != null && state.tally >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => def.targetCount > 1 && state != null
                ? Mathf.Clamp01((float)state.tally / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => def.targetCount > 1 && state != null
                ? $"{state.tally} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Driving".Translate(def.targetCount.Named("TARGET")).ToString();
    }
}
