using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public struct GlyphResult
    {
        public GlyphMargin margin; public float marginScore;
        public GlyphCrest crest; public float crestScore;
        public string message;
        public bool IsValid => margin != GlyphMargin.None && crest != GlyphCrest.None;
    }

    /// <summary>
    /// Separa el dibujo de la libreta en margen externo (trazos grandes) y cresta central (trazos pequeños),
    /// y clasifica cada parte con $P. Tolerancias en BalanceSettings.
    /// </summary>
    public static class GlyphRecognizer
    {
        const float CrestMaxRelativeSize = 0.65f;

        public static GlyphResult Recognize(List<List<Vector2>> strokes, BalanceSettings balance)
        {
            var result = new GlyphResult { margin = GlyphMargin.None, crest = GlyphCrest.None };
            var valid = strokes.FindAll(s => s != null && s.Count > 0);
            if (valid.Count == 0) { result.message = "Dibuja un margen y una cresta."; return result; }

            Rect all = Bounds(valid);
            float allSize = Mathf.Max(all.width, all.height);
            if (allSize < 1f) { result.message = "Trazo demasiado pequeño."; return result; }

            var marginStrokes = new List<List<Vector2>>();
            var crestStrokes = new List<List<Vector2>>();
            foreach (var s in valid)
            {
                var b = Bounds(new List<List<Vector2>> { s });
                float size = Mathf.Max(b.width, b.height);
                if (size >= allSize * CrestMaxRelativeSize) marginStrokes.Add(s); else crestStrokes.Add(s);
            }

            float minScore = balance != null ? balance.recognizerMinScore : 0.25f;
            float pointMax = balance != null ? balance.pointCrestMaxRelativeSize : 0.18f;

            if (marginStrokes.Count > 0)
            {
                var (label, score) = PointCloudRecognizer.Classify(marginStrokes, GlyphTemplateLibrary.Margins);
                result.marginScore = score;
                // Heurística geométrica (conteo de esquinas / trazos rectos), más fiable que $P para círculo/cuadrado/pentágono.
                GlyphMargin byShape = GlyphMargin.None;
                if (marginStrokes.Count == 1)
                {
                    int c = CountCorners(marginStrokes[0]);
                    if (c <= 2) byShape = GlyphMargin.Circle;
                    else if (c == 4) byShape = GlyphMargin.Square;
                    else if (c == 5 || c == 6) byShape = GlyphMargin.Pentagon;
                }
                else if (marginStrokes.Count == 4) byShape = GlyphMargin.Square;
                else if (marginStrokes.Count == 5) byShape = GlyphMargin.Pentagon;

                if (byShape != GlyphMargin.None) result.margin = byShape;
                else if (label != null && score >= minScore) result.margin = (GlyphMargin)Enum.Parse(typeof(GlyphMargin), label);
            }

            if (crestStrokes.Count > 0)
            {
                var cb = Bounds(crestStrokes);
                float rel = Mathf.Max(cb.width, cb.height) / allSize;
                if (rel <= pointMax) { result.crest = GlyphCrest.Point; result.crestScore = 1f; }
                else
                {
                    var (label, score) = PointCloudRecognizer.Classify(crestStrokes, GlyphTemplateLibrary.Crests);
                    result.crestScore = score;
                    if (label != null && score >= minScore) result.crest = (GlyphCrest)Enum.Parse(typeof(GlyphCrest), label);
                }
            }

            if (result.margin == GlyphMargin.None) result.message = marginStrokes.Count == 0 ? "Falta el margen externo." : "Margen no reconocido. Prueba un círculo, cuadrado o pentágono.";
            else if (result.crest == GlyphCrest.None) result.message = crestStrokes.Count == 0 ? "Falta la cresta central." : "Cresta no reconocida. Prueba punto, estrella, arco o espiral.";
            else result.message = "Glifo reconocido.";
            return result;
        }

        /// <summary>Cuenta esquinas de un trazo (método tipo ShortStraw sobre el trazo remuestreado).</summary>
        public static int CountCorners(List<Vector2> stroke, int samples = 64, int window = 3, float ratio = 0.93f)
        {
            var r = ResamplePath(stroke, samples);
            if (r.Count < window * 2 + 2) return 0;
            var b = Bounds(new List<List<Vector2>> { r });
            bool closed = Vector2.Distance(r[0], r[r.Count - 1]) < 0.2f * Mathf.Max(b.width, b.height);
            if (closed) r.RemoveAt(r.Count - 1);
            int m = r.Count;
            var straw = new float[m];
            for (int i = 0; i < m; i++)
            {
                int a = closed ? (i - window + m) % m : Mathf.Max(0, i - window);
                int c = closed ? (i + window) % m : Mathf.Min(m - 1, i + window);
                straw[i] = Vector2.Distance(r[a], r[c]);
            }
            var sorted = (float[])straw.Clone();
            Array.Sort(sorted);
            float thr = sorted[m / 2] * ratio;
            int count = 0, start = closed ? 0 : window, end = closed ? m : m - window;
            for (int i = start; i < end;)
            {
                if (straw[i] < thr) { count++; while (i < end && straw[i] < thr) i++; }
                else i++;
            }
            if (closed && count > 1 && straw[0] < thr && straw[m - 1] < thr) count--;
            return count;
        }

        static List<Vector2> ResamplePath(List<Vector2> pts, int n)
        {
            var result = new List<Vector2>();
            if (pts.Count == 0) return result;
            float total = 0f;
            for (int i = 1; i < pts.Count; i++) total += Vector2.Distance(pts[i - 1], pts[i]);
            if (total <= Mathf.Epsilon) { result.Add(pts[0]); return result; }
            float interval = total / (n - 1), acc = 0f;
            result.Add(pts[0]);
            Vector2 prev = pts[0];
            for (int i = 1; i < pts.Count; i++)
            {
                Vector2 cur = pts[i];
                float d = Vector2.Distance(prev, cur);
                while (acc + d >= interval && d > 0f)
                {
                    float t = (interval - acc) / d;
                    Vector2 q = Vector2.Lerp(prev, cur, t);
                    result.Add(q);
                    prev = q; d = Vector2.Distance(prev, cur); acc = 0f;
                }
                acc += d; prev = cur;
            }
            while (result.Count < n) result.Add(pts[pts.Count - 1]);
            return result;
        }

        static Rect Bounds(List<List<Vector2>> strokes)
        {
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var s in strokes) foreach (var p in s) { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
