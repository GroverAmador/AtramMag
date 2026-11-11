using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Plantillas generadas por código para márgenes y crestas (coordenadas con Y hacia arriba).</summary>
    public static class GlyphTemplateLibrary
    {
        static List<GestureTemplate> _margins, _crests;

        public static List<GestureTemplate> Margins => _margins ??= BuildMargins();
        public static List<GestureTemplate> Crests => _crests ??= BuildCrests();

        static List<Vector2> Polygon(int sides, float startAngleDeg, int pointsPerSide = 8)
        {
            var pts = new List<Vector2>();
            for (int s = 0; s < sides; s++)
            {
                float a0 = (startAngleDeg + 360f * s / sides) * Mathf.Deg2Rad;
                float a1 = (startAngleDeg + 360f * (s + 1) / sides) * Mathf.Deg2Rad;
                var p0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0));
                var p1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                for (int k = 0; k < pointsPerSide; k++) pts.Add(Vector2.Lerp(p0, p1, k / (float)pointsPerSide));
            }
            pts.Add(pts[0]);
            return pts;
        }

        static List<Vector2> Circle(int n = 64, float squashY = 1f)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i <= n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a) * squashY));
            }
            return pts;
        }

        static List<List<Vector2>> One(List<Vector2> s) => new List<List<Vector2>> { s };

        static List<GestureTemplate> BuildMargins()
        {
            var t = new List<GestureTemplate>
            {
                new GestureTemplate(GlyphMargin.Circle.ToString(), One(Circle())),
                new GestureTemplate(GlyphMargin.Circle.ToString(), One(Circle(64, 0.85f))),
                new GestureTemplate(GlyphMargin.Square.ToString(), One(Polygon(4, 45f))),
                new GestureTemplate(GlyphMargin.Pentagon.ToString(), One(Polygon(5, 90f))),
                new GestureTemplate(GlyphMargin.Pentagon.ToString(), One(Polygon(5, 90f + 36f))),
            };
            // Cuadrado dibujado en 4 trazos.
            var sq = Polygon(4, 45f, 8);
            var four = new List<List<Vector2>>();
            for (int s = 0; s < 4; s++) four.Add(sq.GetRange(s * 8, 9));
            t.Add(new GestureTemplate(GlyphMargin.Square.ToString(), four));
            return t;
        }

        static List<Vector2> Pentagram()
        {
            var pts = new List<Vector2>();
            for (int i = 0; i <= 5; i++)
            {
                float a0 = (90f + 144f * i) * Mathf.Deg2Rad, a1 = (90f + 144f * (i + 1)) * Mathf.Deg2Rad;
                var p0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)); var p1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                if (i == 5) { pts.Add(p0); break; }
                for (int k = 0; k < 8; k++) pts.Add(Vector2.Lerp(p0, p1, k / 8f));
            }
            return pts;
        }

        static List<Vector2> OutlineStar()
        {
            var pts = new List<Vector2>();
            for (int i = 0; i <= 10; i++)
            {
                float r = i % 2 == 0 ? 1f : 0.42f;
                float a = (90f + 36f * i) * Mathf.Deg2Rad;
                var p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (pts.Count > 0)
                {
                    var prev = pts[pts.Count - 1];
                    for (int k = 1; k < 4; k++) pts.Add(Vector2.Lerp(prev, p, k / 4f));
                }
                pts.Add(p);
            }
            return pts;
        }

        static List<Vector2> Arc(float centerDeg, float spanDeg = 180f, int n = 32)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i <= n; i++)
            {
                float a = (centerDeg - spanDeg / 2f + spanDeg * i / n) * Mathf.Deg2Rad;
                pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }
            return pts;
        }

        static List<Vector2> Spiral(float turns, bool clockwise, int n = 80)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                float a = t * turns * Mathf.PI * 2f * (clockwise ? -1f : 1f);
                pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (0.08f + t));
            }
            return pts;
        }

        static List<GestureTemplate> BuildCrests()
        {
            var t = new List<GestureTemplate>
            {
                new GestureTemplate(GlyphCrest.Star.ToString(), One(Pentagram())),
                new GestureTemplate(GlyphCrest.Star.ToString(), One(OutlineStar())),
            };
            foreach (float c in new[] { 90f, 270f, 0f, 180f })
            {
                t.Add(new GestureTemplate(GlyphCrest.Arc.ToString(), One(Arc(c))));
                t.Add(new GestureTemplate(GlyphCrest.Arc.ToString(), One(Arc(c, 120f))));
            }
            foreach (float turns in new[] { 2f, 2.75f, 3.5f })
            {
                t.Add(new GestureTemplate(GlyphCrest.Spiral.ToString(), One(Spiral(turns, false))));
                t.Add(new GestureTemplate(GlyphCrest.Spiral.ToString(), One(Spiral(turns, true))));
            }
            return t;
        }
    }
}
