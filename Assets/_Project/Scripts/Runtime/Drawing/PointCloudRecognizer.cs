using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public struct GesturePoint
    {
        public Vector2 p; public int stroke;
        public GesturePoint(Vector2 p, int stroke) { this.p = p; this.stroke = stroke; }
    }

    /// <summary>Plantilla normalizada para $P.</summary>
    public class GestureTemplate
    {
        public string label;
        public GesturePoint[] points;
        public GestureTemplate(string label, List<List<Vector2>> strokes)
        {
            this.label = label;
            points = PointCloudRecognizer.Normalize(PointCloudRecognizer.Flatten(strokes));
        }
    }

    /// <summary>
    /// Reconocedor $P Point-Cloud (Vatavu, Anthony, Wobbrock 2012). Independiente del orden y número de trazos,
    /// tolerante a imprecisiones. Implementación propia.
    /// </summary>
    public static class PointCloudRecognizer
    {
        public const int SampleCount = 32;

        public static List<GesturePoint> Flatten(List<List<Vector2>> strokes)
        {
            var list = new List<GesturePoint>();
            for (int s = 0; s < strokes.Count; s++)
                foreach (var p in strokes[s]) list.Add(new GesturePoint(p, s));
            return list;
        }

        public static (string label, float score) Classify(List<List<Vector2>> strokes, List<GestureTemplate> templates)
        {
            var flat = Flatten(strokes);
            if (flat.Count < 2 || templates == null || templates.Count == 0) return (null, 0f);
            var candidate = Normalize(flat);
            float best = float.MaxValue; string label = null;
            foreach (var t in templates)
            {
                float d = GreedyCloudMatch(candidate, t.points);
                if (d < best) { best = d; label = t.label; }
            }
            float score = Mathf.Max((2.0f - best) / 2.0f, 0f);
            return (label, score);
        }

        public static GesturePoint[] Normalize(List<GesturePoint> pts)
        {
            var r = Resample(pts, SampleCount);
            Scale(r);
            TranslateToOrigin(r);
            return r;
        }

        static float GreedyCloudMatch(GesturePoint[] a, GesturePoint[] b)
        {
            int n = a.Length;
            int step = Mathf.Max(1, Mathf.FloorToInt(Mathf.Pow(n, 0.5f)));
            float min = float.MaxValue;
            for (int i = 0; i < n; i += step)
            {
                min = Mathf.Min(min, CloudDistance(a, b, i));
                min = Mathf.Min(min, CloudDistance(b, a, i));
            }
            return min;
        }

        static float CloudDistance(GesturePoint[] a, GesturePoint[] b, int start)
        {
            int n = a.Length;
            var matched = new bool[n];
            float sum = 0f;
            int i = start;
            do
            {
                int index = -1; float min = float.MaxValue;
                for (int j = 0; j < n; j++)
                {
                    if (matched[j]) continue;
                    float d = (a[i].p - b[j].p).sqrMagnitude;
                    if (d < min) { min = d; index = j; }
                }
                matched[index] = true;
                float weight = 1f - ((i - start + n) % n) / (float)n;
                sum += weight * Mathf.Sqrt(min);
                i = (i + 1) % n;
            } while (i != start);
            return sum;
        }

        static GesturePoint[] Resample(List<GesturePoint> pts, int n)
        {
            float I = PathLength(pts) / (n - 1);
            var src = new List<GesturePoint>(pts);
            var result = new List<GesturePoint>(n) { src[0] };
            if (I <= Mathf.Epsilon)
            {
                while (result.Count < n) result.Add(src[0]);
                return result.ToArray();
            }
            float D = 0f;
            for (int i = 1; i < src.Count; i++)
            {
                if (src[i].stroke == src[i - 1].stroke)
                {
                    float d = Vector2.Distance(src[i - 1].p, src[i].p);
                    if (D + d >= I)
                    {
                        float t = (I - D) / d;
                        var q = new GesturePoint(Vector2.Lerp(src[i - 1].p, src[i].p, t), src[i].stroke);
                        result.Add(q);
                        src.Insert(i, q);
                        D = 0f;
                    }
                    else D += d;
                }
                if (result.Count >= n) break;
            }
            while (result.Count < n) result.Add(src[src.Count - 1]);
            return result.ToArray();
        }

        static float PathLength(List<GesturePoint> pts)
        {
            float d = 0f;
            for (int i = 1; i < pts.Count; i++)
                if (pts[i].stroke == pts[i - 1].stroke) d += Vector2.Distance(pts[i - 1].p, pts[i].p);
            return d;
        }

        static void Scale(GesturePoint[] pts)
        {
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var g in pts) { min = Vector2.Min(min, g.p); max = Vector2.Max(max, g.p); }
            float size = Mathf.Max(max.x - min.x, max.y - min.y);
            if (size < Mathf.Epsilon) size = 1f;
            for (int i = 0; i < pts.Length; i++) pts[i].p = (pts[i].p - min) / size;
        }

        static void TranslateToOrigin(GesturePoint[] pts)
        {
            Vector2 c = Vector2.zero;
            foreach (var g in pts) c += g.p;
            c /= pts.Length;
            for (int i = 0; i < pts.Length; i++) pts[i].p -= c;
        }
    }
}
