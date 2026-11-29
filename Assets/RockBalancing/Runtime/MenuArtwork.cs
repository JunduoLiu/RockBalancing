using UnityEngine;
using UnityEngine.UI;

namespace RockBalancing
{
    // Small vector illustrations stay crisp at any phone resolution.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MenuArtwork : MaskableGraphic
    {
        public enum Motif { Stones, Hilltop, Arcade }
        public Motif Kind;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Color sage = new Color32(125, 145, 112, 255);
            Color dark = new Color32(63, 85, 72, 255);
            Color light = new Color32(193, 204, 172, 255);
            Color gold = new Color32(206, 168, 102, 255);
            if (Kind == Motif.Stones)
            {
                Ellipse(mesh, .72f, .72f, .17f, .20f, new Color32(231, 216, 182, 255));
                Ellipse(mesh, .48f, .14f, .42f, .025f, new Color32(215, 218, 203, 255));
                Rock(mesh, .17f, .17f, .63f, .22f, dark);
                Rock(mesh, .28f, .40f, .43f, .20f, sage);
                Rock(mesh, .39f, .61f, .24f, .16f, light);
            }
            else if (Kind == Motif.Hilltop)
            {
                Ellipse(mesh, .75f, .78f, .12f, .11f, gold);
                Polygon(mesh, light, new Vector2(.02f,.15f), new Vector2(.20f,.46f), new Vector2(.48f,.61f), new Vector2(.70f,.40f), new Vector2(.98f,.15f));
                Polygon(mesh, sage, new Vector2(.02f,.15f), new Vector2(.36f,.40f), new Vector2(.56f,.44f), new Vector2(.98f,.15f));
                Rock(mesh, .35f, .45f, .31f, .12f, dark);
                Rock(mesh, .42f, .58f, .20f, .10f, sage);
                Rock(mesh, .47f, .69f, .12f, .09f, dark);
            }
            else
            {
                Polygon(mesh, sage, new Vector2(.22f,.08f), new Vector2(.18f,.88f), new Vector2(.77f,.88f), new Vector2(.81f,.08f));
                Box(mesh, .26f, .73f, .43f, .08f, gold);
                Box(mesh, .27f, .39f, .43f, .29f, dark);
                Rock(mesh, .33f, .43f, .31f, .08f, light);
                Rock(mesh, .40f, .52f, .18f, .08f, gold);
                Polygon(mesh, light, new Vector2(.19f,.34f), new Vector2(.77f,.34f), new Vector2(.85f,.25f), new Vector2(.13f,.25f));
                Box(mesh, .29f, .30f, .02f, .08f, dark);
                Ellipse(mesh, .30f, .39f, .035f, .03f, gold);
                Ellipse(mesh, .64f, .295f, .035f, .018f, gold);
                Box(mesh, .42f, .12f, .18f, .035f, dark);
            }
        }

        void Rock(VertexHelper mesh, float x, float y, float w, float h, Color c)
        {
            Polygon(mesh, c, new Vector2(x,y+h*.26f), new Vector2(x+w*.12f,y+h*.80f),
                new Vector2(x+w*.42f,y+h), new Vector2(x+w*.82f,y+h*.85f),
                new Vector2(x+w,y+h*.32f), new Vector2(x+w*.77f,y), new Vector2(x+w*.20f,y));
        }

        void Box(VertexHelper mesh, float x, float y, float w, float h, Color c) =>
            Polygon(mesh, c, new Vector2(x,y), new Vector2(x+w,y), new Vector2(x+w,y+h), new Vector2(x,y+h));

        void Ellipse(VertexHelper mesh, float x, float y, float rx, float ry, Color c)
        {
            var points = new Vector2[48];
            for (int i=0;i<points.Length;i++)
            {
                float a = i * Mathf.PI * 2 / points.Length;
                points[i] = new Vector2(x + Mathf.Cos(a)*rx, y + Mathf.Sin(a)*ry);
            }
            Polygon(mesh, c, points);
        }

        void Polygon(VertexHelper mesh, Color c, params Vector2[] points)
        {
            var rect = rectTransform.rect;
            int start = mesh.currentVertCount;
            foreach (var p in points)
                mesh.AddVert(new Vector3(rect.xMin+p.x*rect.width, rect.yMin+p.y*rect.height, 0), c, Vector2.zero);
            for (int i=1;i<points.Length-1;i++) mesh.AddTriangle(start, start+i, start+i+1);
        }
    }
}
