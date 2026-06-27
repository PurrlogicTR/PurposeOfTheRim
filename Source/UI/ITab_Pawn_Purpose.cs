using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Onglet "Aspiration" facon collection : une carte par element, accent de couleur
    // selon la rarete, barres de progression, support d'icones. Sur un colon/prisonnier :
    // drive + objectifs (reveles) + cauchemar. Sur tout autre humanlike : "inconnu".
    // Hauteurs de carte DYNAMIQUES : chaque carte grandit pour contenir son texte enroule
    // (plus aucune coupure de label, description ou barre).
    public class ITab_Pawn_Purpose : ITab
    {
        private Vector2 scrollPos = Vector2.zero;

        private static readonly Color CardBg = new Color(0.16f, 0.16f, 0.19f, 0.55f);
        private static readonly Color CardBgHidden = new Color(0.12f, 0.12f, 0.14f, 0.45f);
        private static readonly Color Grey = new Color(0.72f, 0.72f, 0.74f);
        private static readonly Color Good = new Color(0.50f, 0.86f, 0.52f);
        private static readonly Color FearColor = new Color(0.85f, 0.32f, 0.32f);
        private static readonly Color HiddenAccent = new Color(0.45f, 0.45f, 0.48f);

        private const float PadX = 10f;
        private const float PadY = 8f;
        private const float Gap = 6f;
        private const float DriveIcon = 50f;
        private const float RowIcon = 34f;

        public ITab_Pawn_Purpose()
        {
            size = new Vector2(520f, 480f);
            labelKey = "Purpose_TabPurpose";
            tutorTag = "PurposePurpose";
        }

        public override bool IsVisible
        {
            get
            {
                Pawn p = SelPawn;
                return p?.RaceProps != null && p.RaceProps.Humanlike && p.RaceProps.IsFlesh;
            }
        }

        protected override void FillTab()
        {
            Pawn pawn = SelPawn;
            if (pawn == null) return;

            Rect outer = new Rect(0f, 20f, size.x, size.y - 20f).ContractedBy(12f);

            if (!PurposeUtil.IsTracked(pawn))
            {
                DrawCentered(outer, "Purpose_UnknownTitle".Translate(), "Purpose_UnknownBody".Translate());
                return;
            }

            // Lecture seule : l'assignation reste exclusivement dans le tick du moteur
            // (jamais d'effet de bord pendant le rendu). Un colon non encore assigne
            // affiche "rien pour l'instant" le temps du prochain tick horaire.
            var pp = GameComponent_PurposeTracker.Get()?.Get(pawn);
            if (pp?.drive == null)
            {
                DrawCentered(outer, "Purpose_NoInnerLife".Translate(), null);
                return;
            }

            float width = outer.width - 16f;

            // Pre-calcul de la mise en page (progression evaluee une seule fois par objectif).
            float driveH = DriveCardHeight(pp.drive, width);
            var objHeights = new List<float>();
            var objProg = new List<float>();
            var objLabel = new List<string>();
            foreach (var os in pp.objectives)
            {
                if (os?.def == null) { objHeights.Add(0f); objProg.Add(-1f); objLabel.Add(null); continue; }
                float prog = (os.revealed && !os.completed) ? (os.def.Worker?.Progress(pawn, os) ?? -1f) : -1f;
                string pl = (os.revealed && !os.completed) ? os.def.Worker?.ProgressLabel(pawn, os) : null;
                objProg.Add(prog);
                objLabel.Add(pl);
                objHeights.Add(ObjectiveCardHeight(os, width, prog, pl));
            }
            float nmH = pp.nightmare?.def != null ? NightmareCardHeight(pp.nightmare, width) : 0f;

            float total = driveH + 10f + 20f;
            for (int i = 0; i < objHeights.Count; i++)
                if (pp.objectives[i]?.def != null) total += objHeights[i] + Gap;
            if (nmH > 0f) total += nmH + Gap;
            total += 12f;

            Rect view = new Rect(0f, 0f, width, Mathf.Max(total, outer.height));
            Widgets.BeginScrollView(outer, ref scrollPos, view);
            float y = 0f;

            DrawDriveCard(new Rect(0f, y, view.width, driveH), pp.drive);
            y += driveH + 10f;

            Text.Font = GameFont.Tiny;
            GUI.color = Grey;
            Widgets.Label(new Rect(2f, y, view.width, 18f), "Purpose_GoalsHeader".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            y += 20f;

            for (int i = 0; i < pp.objectives.Count; i++)
            {
                var os = pp.objectives[i];
                if (os?.def == null) continue;
                DrawObjectiveCard(new Rect(0f, y, view.width, objHeights[i]), os, objProg[i], objLabel[i]);
                y += objHeights[i] + Gap;
            }

            if (nmH > 0f)
            {
                DrawNightmareCard(new Rect(0f, y, view.width, nmH), pp.nightmare);
                y += nmH + Gap;
            }

            Widgets.EndScrollView();
        }

        // ---- Mesures ----

        private static float TextH(string s, float w, GameFont font)
        {
            GameFont prev = Text.Font;
            Text.Font = font;
            float h = Text.CalcHeight(s.NullOrEmpty() ? " " : s, w);
            Text.Font = prev;
            return h;
        }

        private static float RarityTagWidth(PurposeRarity rarity)
        {
            GameFont prev = Text.Font;
            Text.Font = GameFont.Tiny;
            float w = Text.CalcSize(rarity.Label().CapitalizeFirst()).x + 4f;
            Text.Font = prev;
            return w;
        }

        private float DriveCardHeight(DriveDef drive, float width)
        {
            float tw = width - (PadX + 2f + DriveIcon + 12f) - 12f;
            float titleH = TextH(drive.LabelCap, tw, GameFont.Medium);
            float descH = drive.description.NullOrEmpty() ? 0f : TextH(drive.description, tw, GameFont.Tiny);
            float content = PadY + titleH + 2f + 16f + (descH > 0f ? 4f + descH : 0f) + PadY;
            return Mathf.Max(content, DriveIcon + 2f * PadY + 8f);
        }

        private float ObjectiveCardHeight(ObjectiveState os, float width, float prog, string pl)
        {
            float tx = PadX + RowIcon + PadX;
            float tw = width - tx - 12f;
            if (!os.revealed)
                return PadY + 22f + 2f + 16f + PadY;

            float labelW = tw - RarityTagWidth(os.def.rarity) - 6f;
            float labelH = TextH(os.def.LabelCap, labelW, GameFont.Small);

            float belowH = 0f;
            if (os.completed) belowH = 20f;
            else if (prog >= 0f) belowH = 14f;
            else if (!pl.NullOrEmpty()) belowH = 16f;

            float content = PadY + labelH + (belowH > 0f ? 4f + belowH : 0f) + PadY;
            return Mathf.Max(content, RowIcon + 2f * PadY);
        }

        private float NightmareCardHeight(NightmareState nm, float width)
        {
            float tx = PadX + RowIcon + PadX;
            float tw = width - tx - 12f;
            string label = nm.revealed ? nm.def.LabelCap.ToString() : "Purpose_HiddenFear".Translate().ToString();
            float labelH = TextH(label, tw, GameFont.Small);
            float content = PadY + 16f + 2f + labelH + PadY;
            return Mathf.Max(content, RowIcon + 2f * PadY);
        }

        // ---- Rendu ----

        private void DrawDriveCard(Rect rect, DriveDef drive)
        {
            Color accent = drive.rarity.Color();
            Widgets.DrawBoxSolid(rect, CardBg);
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 4f, rect.height), accent);

            Rect iconR = new Rect(rect.x + PadX + 2f, rect.y + PadY, DriveIcon, DriveIcon);
            DrawBadge(iconR, drive.iconPath, accent);

            float tx = iconR.xMax + 12f;
            float tw = rect.xMax - tx - 12f;
            float yy = rect.y + PadY;

            Text.Font = GameFont.Medium;
            float titleH = Text.CalcHeight(drive.LabelCap, tw);
            Widgets.Label(new Rect(tx, yy, tw, titleH), drive.LabelCap);
            yy += titleH + 2f;

            Text.Font = GameFont.Tiny;
            GUI.color = accent;
            Widgets.Label(new Rect(tx, yy, tw, 16f), drive.rarity.Label().CapitalizeFirst());
            yy += 16f;

            if (!drive.description.NullOrEmpty())
            {
                yy += 4f;
                GUI.color = Grey;
                float descH = Text.CalcHeight(drive.description, tw);
                Widgets.Label(new Rect(tx, yy, tw, descH), drive.description);
            }

            GUI.color = Color.white;
            Text.Font = GameFont.Small;
        }

        private void DrawObjectiveCard(Rect rect, ObjectiveState os, float prog, string pl)
        {
            var def = os.def;
            Color accent = def.rarity.Color();
            bool hidden = !os.revealed;

            Widgets.DrawBoxSolid(rect, hidden ? CardBgHidden : CardBg);
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 4f, rect.height), hidden ? HiddenAccent : accent);

            Rect iconR = new Rect(rect.x + PadX, rect.y + (rect.height - RowIcon) / 2f, RowIcon, RowIcon);
            DrawBadge(iconR, hidden ? null : def.iconPath, hidden ? HiddenAccent : accent);

            float tx = iconR.xMax + PadX;
            float tw = rect.xMax - tx - 12f;

            if (hidden)
            {
                GUI.color = Grey;
                Widgets.Label(new Rect(tx, rect.y + PadY, tw, 22f), "???");
                Text.Font = GameFont.Tiny;
                Widgets.Label(new Rect(tx, rect.y + PadY + 22f, tw, 16f), "Purpose_HiddenDream".Translate());
                Text.Font = GameFont.Small;
                GUI.color = Color.white;
                return;
            }

            // Rarete en haut a droite.
            string rar = def.rarity.Label().CapitalizeFirst();
            float rw = RarityTagWidth(def.rarity);
            Text.Font = GameFont.Tiny;
            GUI.color = accent;
            Widgets.Label(new Rect(rect.xMax - rw - 10f, rect.y + PadY, rw, 16f), rar);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;

            float labelW = tw - rw - 6f;
            float labelH = Text.CalcHeight(def.LabelCap, labelW);
            Widgets.Label(new Rect(tx, rect.y + PadY, labelW, labelH), def.LabelCap);

            float by = rect.y + PadY + labelH + 4f;

            if (os.completed)
            {
                GUI.color = Good;
                Widgets.Label(new Rect(tx, by, tw, 20f), "✓ " + "Purpose_Fulfilled".Translate().CapitalizeFirst());
                GUI.color = Color.white;
                return;
            }

            if (prog >= 0f)
            {
                Rect bar = new Rect(tx, by, tw - 4f, 12f);
                Widgets.DrawBoxSolid(bar, new Color(0f, 0f, 0f, 0.35f));
                Widgets.DrawBoxSolid(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(prog), bar.height), accent);
                if (!pl.NullOrEmpty())
                {
                    Text.Anchor = TextAnchor.MiddleCenter;
                    Text.Font = GameFont.Tiny;
                    Widgets.Label(bar, pl);
                    Text.Anchor = TextAnchor.UpperLeft;
                    Text.Font = GameFont.Small;
                }
            }
            else if (!pl.NullOrEmpty())
            {
                GUI.color = Grey;
                Text.Font = GameFont.Tiny;
                Widgets.Label(new Rect(tx, by, tw, 16f), pl);
                Text.Font = GameFont.Small;
                GUI.color = Color.white;
            }
        }

        private void DrawNightmareCard(Rect rect, NightmareState nm)
        {
            Widgets.DrawBoxSolid(rect, CardBg);
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 4f, rect.height), FearColor);

            Rect iconR = new Rect(rect.x + PadX, rect.y + (rect.height - RowIcon) / 2f, RowIcon, RowIcon);
            DrawBadge(iconR, nm.revealed ? nm.def.iconPath : null, FearColor);

            float tx = iconR.xMax + PadX;
            float tw = rect.xMax - tx - 12f;

            Text.Font = GameFont.Tiny;
            GUI.color = FearColor;
            Widgets.Label(new Rect(tx, rect.y + PadY, tw, 16f), "Purpose_FearHeader".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;

            float yy = rect.y + PadY + 18f;
            if (nm.revealed)
            {
                float h = Text.CalcHeight(nm.def.LabelCap, tw);
                Widgets.Label(new Rect(tx, yy, tw, h), nm.def.LabelCap);
            }
            else
            {
                GUI.color = Grey;
                string hf = "Purpose_HiddenFear".Translate();
                float h = Text.CalcHeight(hf, tw);
                Widgets.Label(new Rect(tx, yy, tw, h), hf);
                GUI.color = Color.white;
            }
        }

        // Icone si presente, sinon pastille de couleur de rarete.
        private void DrawBadge(Rect r, string iconPath, Color accent)
        {
            var tex = PurposeIcons.Get(iconPath);
            if (tex != null)
            {
                GUI.DrawTexture(r, tex, ScaleMode.ScaleToFit);
                return;
            }
            Widgets.DrawBoxSolid(r, new Color(accent.r, accent.g, accent.b, 0.20f));
            Widgets.DrawBox(r, 1);
            GUI.color = accent;
            Widgets.DrawBoxSolid(r.ContractedBy(r.width * 0.34f), accent);
            GUI.color = Color.white;
        }

        private void DrawCentered(Rect rect, string title, string body)
        {
            Text.Anchor = TextAnchor.MiddleCenter;
            if (body.NullOrEmpty())
            {
                Widgets.Label(rect, title);
            }
            else
            {
                Widgets.Label(new Rect(rect.x, rect.y, rect.width, rect.height / 2f), title);
                GUI.color = Grey;
                Text.Font = GameFont.Tiny;
                Widgets.Label(new Rect(rect.x, rect.y + rect.height / 2f - 10f, rect.width, rect.height / 2f), body);
                Text.Font = GameFont.Small;
                GUI.color = Color.white;
            }
            Text.Anchor = TextAnchor.UpperLeft;
        }
    }
}
