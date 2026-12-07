using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    public enum PurposeToastKind
    {
        Reveal,
        Triumph,
        Goal,
        Dread,
    }

    // Le temps reel garde l'animation active quand le jeu est en pause.
    public class PurposeToast
    {
        public string title;
        public string body;
        public Color accent;
        public Texture2D icon;
        public Pawn target;
        public float spawnRealtime;
        public float duration = 6.5f;

        // Hauteurs mesurees une seule fois (le texte et la largeur ne changent pas).
        public bool measured;
        public float height;
        public float titleH;
        public float bodyH;

        private const float SlideInDur = 0.38f;
        private const float FadeOutDur = 0.7f;

        public float Alpha(float elapsed)
        {
            float fin = Mathf.Clamp01(elapsed / SlideInDur);
            float fout = Mathf.Clamp01((duration - elapsed) / FadeOutDur);
            return Mathf.Min(fin, fout);
        }

        public float SlideProgress(float elapsed)
        {
            float t = Mathf.Clamp01(elapsed / SlideInDur);
            return 1f - Mathf.Pow(1f - t, 3f);
        }

        public bool Expired(float now) => now - spawnRealtime >= duration;
    }

    // File de notifications dessinee par le Postfix UIRoot_Play.
    public static class PurposeNotify
    {
        private const int MaxVisible = 3;
        private const float Width = 432f;
        private const float PadX = 12f;
        private const float PadY = 9f;
        private const float Portrait = 46f;
        private const float IconBadge = 22f;
        private const float Gap = 8f;
        private const float BottomMargin = 64f;
        private const float MinHeight = 60f;

        private static readonly Queue<PurposeToast> pending = new Queue<PurposeToast>();
        private static readonly List<PurposeToast> active = new List<PurposeToast>();

        public static void Push(string title, string body, PurposeToastKind kind,
            Pawn target = null, Texture2D icon = null)
        {
            if (string.IsNullOrEmpty(title)) return;
            pending.Enqueue(new PurposeToast
            {
                title = title,
                body = body ?? string.Empty,
                accent = Accent(kind),
                target = target,
                icon = icon,
            });
        }

        private static Color Accent(PurposeToastKind kind)
        {
            switch (kind)
            {
                case PurposeToastKind.Triumph: return new Color(1.00f, 0.84f, 0.40f);
                case PurposeToastKind.Goal: return new Color(0.45f, 0.80f, 0.45f);
                case PurposeToastKind.Dread: return new Color(0.86f, 0.33f, 0.31f);
                default: return new Color(0.42f, 0.64f, 0.93f);
            }
        }

        public static void Clear()
        {
            pending.Clear();
            active.Clear();
        }

        public static void OnGUI()
        {
            try
            {
                float now = Time.realtimeSinceStartup;
                // Evite une lambda capturee dans OnGUI.
                for (int i = active.Count - 1; i >= 0; i--)
                    if (active[i].Expired(now)) active.RemoveAt(i);
                while (active.Count < MaxVisible && pending.Count > 0)
                {
                    PurposeToast t = pending.Dequeue();
                    t.spawnRealtime = now;
                    active.Add(t);
                }
                if (active.Count == 0) return;

                float textW = Width - (PadX + Portrait + 12f) - PadX;
                float cursorBottom = UI.screenHeight - BottomMargin;
                int clicked = -1;
                for (int i = active.Count - 1; i >= 0; i--)
                {
                    PurposeToast t = active[i];
                    float elapsed = now - t.spawnRealtime;
                    float alpha = t.Alpha(elapsed);
                    float slide = t.SlideProgress(elapsed);
                    if (!t.measured)
                    {
                        t.height = MeasureHeight(t, textW, out t.titleH, out t.bodyH);
                        t.measured = true;
                    }
                    float h = t.height;
                    float titleH = t.titleH;
                    float bodyH = t.bodyH;

                    float rise = (1f - slide) * 36f;
                    Rect rect = new Rect((UI.screenWidth - Width) / 2f, cursorBottom - h + rise, Width, h);

                    Draw(t, rect, alpha, titleH, bodyH);

                    if (Event.current.type == EventType.MouseDown
                        && Mouse.IsOver(rect) && alpha > 0.4f)
                    {
                        clicked = i;
                        Event.current.Use();
                    }
                    cursorBottom -= (h + Gap);
                }

                if (clicked >= 0)
                {
                    PurposeToast t = active[clicked];
                    if (t.target != null && t.target.Spawned)
                        CameraJumper.TryJumpAndSelect(t.target);
                    active.RemoveAt(clicked);
                }
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Purpose] toast draw error: " + e, 0x70A57);
                ResetGUI();
            }
        }

        // Mesure le texte une fois avant le dessin.
        private static float MeasureHeight(PurposeToast t, float textW, out float titleH, out float bodyH)
        {
            Text.Font = GameFont.Small;
            titleH = Text.CalcHeight(t.title, textW);
            Text.Font = GameFont.Tiny;
            bodyH = string.IsNullOrEmpty(t.body) ? 0f : Text.CalcHeight(t.body, textW);
            Text.Font = GameFont.Small;
            return Mathf.Max(MinHeight, PadY + titleH + 2f + bodyH + PadY);
        }

        private static void Draw(PurposeToast t, Rect rect, float alpha, float titleH, float bodyH)
        {
            if (alpha <= 0.01f) return;

            // Ombre portee douce.
            Widgets.DrawBoxSolid(new Rect(rect.x + 3f, rect.y + 4f, rect.width, rect.height),
                new Color(0f, 0f, 0f, 0.33f * alpha));
            // Panneau verre sombre.
            Widgets.DrawBoxSolid(rect, new Color(0.09f, 0.10f, 0.12f, 0.95f * alpha));
            // Barre d'accent a gauche.
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 4f, rect.height), WithA(t.accent, alpha));
            // Liseré discret de la couleur d'accent.
            GUI.color = new Color(t.accent.r, t.accent.g, t.accent.b, 0.55f * alpha);
            Widgets.DrawBox(rect, 1);
            GUI.color = Color.white;

            // Vignette du pawn concerne, centree verticalement.
            Rect portraitR = new Rect(rect.x + PadX, rect.y + (rect.height - Portrait) / 2f, Portrait, Portrait);
            bool drewPortrait = false;
            if (t.target != null)
            {
                try
                {
                    var pt = PortraitsCache.Get(t.target, new Vector2(Portrait, Portrait), Rot4.South);
                    if (pt != null)
                    {
                        GUI.color = WithA(Color.white, alpha);
                        GUI.DrawTexture(portraitR, pt, ScaleMode.ScaleToFit);
                        GUI.color = Color.white;
                        drewPortrait = true;
                    }
                }
                catch (Exception ex)
                {
                    Log.ErrorOnce("[Purpose] portrait render failed: " + ex.Message, 0x70B11);
                }
            }

            // Icone de drive : pastille en coin de la vignette, ou centree s'il n'y a pas de vignette.
            if (t.icon != null)
            {
                Rect ir = drewPortrait
                    ? new Rect(portraitR.xMax - IconBadge, portraitR.yMax - IconBadge, IconBadge, IconBadge)
                    : portraitR;
                if (drewPortrait)
                    Widgets.DrawBoxSolid(ir, new Color(0.09f, 0.10f, 0.12f, 0.92f * alpha));
                GUI.color = WithA(Color.white, alpha);
                GUI.DrawTexture(ir, t.icon, ScaleMode.ScaleToFit);
                GUI.color = Color.white;
            }

            float textX = rect.x + PadX + Portrait + 12f;
            float textW = rect.xMax - textX - PadX;

            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
            GUI.color = WithA(new Color(0.96f, 0.96f, 0.98f), alpha);
            Widgets.Label(new Rect(textX, rect.y + PadY, textW, titleH), t.title);

            Text.Font = GameFont.Tiny;
            GUI.color = WithA(new Color(0.78f, 0.80f, 0.84f), alpha);
            Widgets.Label(new Rect(textX, rect.y + PadY + titleH + 2f, textW, bodyH), t.body);

            ResetGUI();
        }

        private static Color WithA(Color c, float a) => new Color(c.r, c.g, c.b, c.a * a);

        private static void ResetGUI()
        {
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
        }
    }
}
