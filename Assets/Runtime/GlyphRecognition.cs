using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    internal static class GlyphRecognition
    {
        internal static readonly Vector2[][][] Shapes =
        {
            new[] { Path(-.95f,.75f, -.67f,-.32f, -.37f,.04f, 0,-.94f, .28f,.02f, .56f,-.35f, .95f,.75f) },
            new[] { Path(-1,.35f, -.73,0, -.44,-.34, -.19,-.35, .12,0, .4,.34, .68,.3, 1,-.27) },
            new[] { Path(.98,.18, .64,-.67, -.16,-.89, -.81,-.49, -.92,.26, -.43,.77, .28,.68, .53,.24, .24,-.13, -.15,-.06) },
            new[] { Path(0,-.95, .79,0, 0,.95, -.79,0, 0,-.95) },
            new[] { Path(-.47,-.86, -.47,.86), Path(.47,-.86, .47,.86) },
            new[] { Path(0,-.88, 0,.88), Path(-.81,0, .81,0) }
        };

        internal static string Failure(List<List<Vector2>> drawn, int glyph)
        {
            for (int i = 0; i < drawn.Count; i++)
            {
                List<Vector2> stroke = drawn[i];
                if (stroke.Count < 9) continue;
                for (int end = stroke.Count; end >= 9; end--)
                {
                    if (TryRing(drawn, i, 0, end, glyph, out bool shape) && shape) return null;
                    if (end < stroke.Count && TryRing(drawn, i, stroke.Count - end, end, glyph, out shape) && shape) return null;
                }
            }
            for (int i = 0; i < drawn.Count; i++)
                if (TryRing(drawn, i, 0, drawn[i].Count, glyph, out _))
                    return "El aro es válido. Revisa el glifo interior.";
            return "Cierra el aro exterior con un contorno redondo.";
        }

        static bool TryRing(List<List<Vector2>> drawn, int index, int start, int count, int glyph, out bool shape)
        {
            shape = false;
            if (count < 9) return false;
            List<Vector2> stroke = drawn[index];
            Vector2 min = stroke[start], max = min;
            for (int i = start + 1; i < start + count; i++)
            {
                min = Vector2.Min(min, stroke[i]); max = Vector2.Max(max, stroke[i]);
            }
            Vector2 size = max - min;
            float diameter = Mathf.Max(size.x, size.y);
            if (Mathf.Min(size.x, size.y) < Mathf.Max(30, diameter * .62f) ||
                Vector2.Distance(stroke[start], stroke[start + count - 1]) > diameter * .23f) return false;
            Vector2 center = (min + max) * .5f;
            float arc = 0, error = 0;
            for (int i = start; i < start + count; i++)
            {
                Vector2 delta = stroke[i] - center;
                Vector2 unit = new(delta.x * 2 / size.x, delta.y * 2 / size.y);
                error += Mathf.Abs(unit.magnitude - 1);
                if (i > start)
                    arc += Vector2.SignedAngle(stroke[i - 1] - center, delta);
            }
            if (error / count > .23f || Mathf.Abs(arc) < 285 || Mathf.Abs(arc) > 445) return false;

            var inside = new List<Vector2>();
            for (int i = 0; i < drawn.Count; i++)
            {
                if (i != index) Sample(drawn[i], inside);
                else
                {
                    if (start > 1) Sample(stroke.GetRange(0, start), inside);
                    int end = start + count;
                    if (stroke.Count - end > 1) Sample(stroke.GetRange(end, stroke.Count - end), inside);
                }
            }
            if (inside.Count < 6) return true;
            int interior = inside.FindAll(point => Vector2.Distance(point, center) <= diameter * .49f).Count;
            if (interior < inside.Count * .85f) return true;
            Normalize(inside);
            float score = Score(inside, glyph);
            if (score > .32f) return true;
            for (int other = 0; other < Shapes.Length; other++)
                if (other != glyph && Score(inside, other) < score + .025f) return true;
            shape = true;
            return true;
        }

        static float Score(List<Vector2> inside, int glyph)
        {
            var expected = new List<Vector2>();
            foreach (Vector2[] path in Shapes[glyph]) Sample(path, expected);
            Normalize(expected);
            return Distance(inside, expected) + Distance(expected, inside);
        }

        static Vector2[] Path(params double[] xy)
        {
            var points = new Vector2[xy.Length / 2];
            for (int i = 0; i < points.Length; i++) points[i] = new Vector2((float)xy[2 * i], (float)xy[2 * i + 1]);
            return points;
        }

        static void Sample(IReadOnlyList<Vector2> path, List<Vector2> output)
        {
            float length = 0;
            for (int i = 1; i < path.Count; i++) length += Vector2.Distance(path[i - 1], path[i]);
            if (length == 0) return;
            for (int i = 1; i < path.Count; i++)
            {
                int steps = Mathf.Clamp(Mathf.CeilToInt(35 * Vector2.Distance(path[i - 1], path[i]) / length), 1, 35);
                for (int j = 0; j < steps; j++) output.Add(Vector2.Lerp(path[i - 1], path[i], (float)j / steps));
            }
            output.Add(path[path.Count - 1]);
        }

        static void Normalize(List<Vector2> points)
        {
            Vector2 min = points[0], max = min;
            foreach (Vector2 point in points) { min = Vector2.Min(min, point); max = Vector2.Max(max, point); }
            float scale = Mathf.Max(max.x - min.x, max.y - min.y);
            for (int i = 0; i < points.Count; i++) points[i] = (points[i] - (min + max) * .5f) / scale;
        }

        static float Distance(List<Vector2> from, List<Vector2> to)
        {
            float total = 0;
            foreach (Vector2 point in from)
            {
                float nearest = float.PositiveInfinity;
                foreach (Vector2 other in to) nearest = Mathf.Min(nearest, (point - other).sqrMagnitude);
                total += Mathf.Sqrt(nearest);
            }
            return total / from.Count;
        }
    }
}
