using System;
using System.Collections.Generic;
using Verse;

namespace PurposeOfTheRim
{
    // Stocke la vie interieure de chaque pawn et fera tourner le moteur (revelation,
    // accomplissement, cauchemars) ~ toutes les heures de jeu. Auto-instancie par
    // RimWorld via le constructeur (Game) (aucune declaration XML necessaire).
    public class GameComponent_PurposeTracker : GameComponent
    {
        private const int TickInterval = 2500; // ~1 heure de jeu

        private Dictionary<Pawn, PawnPurpose> data = new Dictionary<Pawn, PawnPurpose>();
        private List<Pawn> scribeKeys;
        private List<PawnPurpose> scribeVals;

        public GameComponent_PurposeTracker(Game game) { }

        public static GameComponent_PurposeTracker Get()
            => Current.Game?.GetComponent<GameComponent_PurposeTracker>();

        public PawnPurpose Get(Pawn pawn)
            => pawn != null && data.TryGetValue(pawn, out var v) ? v : null;

        public bool Has(Pawn pawn) => pawn != null && data.ContainsKey(pawn);

        public void Set(Pawn pawn, PawnPurpose purpose)
        {
            if (pawn == null || purpose == null) return;
            data[pawn] = purpose;
        }

        public void Remove(Pawn pawn)
        {
            if (pawn != null) data.Remove(pawn);
        }

        public IEnumerable<KeyValuePair<Pawn, PawnPurpose>> All => data;

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % TickInterval != 0) return;
            PurposeEngine.Tick(this);
        }

        // Les bandeaux sont statiques : sans ce nettoyage, ceux de la partie precedente (et
        // leurs pawns) s'afficheraient dans la partie chargee ou nouvelle.
        public override void FinalizeInit()
        {
            base.FinalizeInit();
            PurposeNotify.Clear();
        }

        public override void ExposeData()
        {
            // Un pawn detruit entre deux purges horaires ne se resout plus au chargement
            // ("Null key while loading dictionary") : on applique la purge avant d'ecrire.
            // La purge ne doit jamais faire echouer la sauvegarde : en cas d'erreur, on ecrit
            // la memoire telle quelle.
            if (Scribe.mode == LoadSaveMode.Saving && data != null)
            {
                try
                {
                    var forgotten = new List<Pawn>();
                    foreach (var kv in data)
                        if (PurposeUtil.ShouldForget(kv.Key)) forgotten.Add(kv.Key);
                    for (int i = 0; i < forgotten.Count; i++)
                        data.Remove(forgotten[i]);
                }
                catch (Exception e)
                {
                    Log.ErrorOnce("[Purpose of the Rim] purge before saving failed: " + e, 0x5A7E01);
                }
            }
            Scribe_Collections.Look(ref data, "data", LookMode.Reference, LookMode.Deep,
                ref scribeKeys, ref scribeVals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && data == null)
                data = new Dictionary<Pawn, PawnPurpose>();
        }
    }
}
