using UnityEngine;

namespace _Members.LYG.Effects
{
    internal static class SpriteAfterimageMesh
    {
        public static Mesh Create(int columns, int rows)
        {
            var vertices = new Vector3[(columns + 1) * (rows + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[columns * rows * 6];
            int index = 0;

            for (int y = 0; y <= rows; y++)
            {
                for (int x = 0; x <= columns; x++)
                {
                    int vertex = y * (columns + 1) + x;
                    uv[vertex] = new Vector2((float)x / columns, (float)y / rows);
                    vertices[vertex] = uv[vertex];
                    if (x == columns || y == rows)
                        continue;

                    triangles[index++] = vertex;
                    triangles[index++] = vertex + columns + 1;
                    triangles[index++] = vertex + 1;
                    triangles[index++] = vertex + 1;
                    triangles[index++] = vertex + columns + 1;
                    triangles[index++] = vertex + columns + 2;
                }
            }

            return new Mesh
            {
                name = "Sprite Afterimage Grid",
                hideFlags = HideFlags.HideAndDontSave,
                vertices = vertices,
                uv = uv,
                triangles = triangles
            };
        }

        public static bool TryGetUVTransform(Sprite sprite, out Vector2 origin,
            out Vector2 axisX, out Vector2 axisY)
        {
            origin = axisX = axisY = Vector2.zero;
            // Tight atlas packing can place another sprite inside the rectangular sampling area.
            if (sprite.packed && sprite.packingMode == SpritePackingMode.Tight)
                return false;

            Vector2[] vertices = sprite.vertices;
            Vector2[] uv = sprite.uv;
            if (vertices.Length < 3)
                return false;

            Vector2 size = sprite.rect.size / sprite.pixelsPerUnit;
            Vector2 minimum = -sprite.pivot / sprite.pixelsPerUnit;
            Vector2 first = (vertices[0] - minimum) / size;
            for (int i = 1; i < vertices.Length - 1; i++)
            {
                Vector2 a = (vertices[i] - vertices[0]) / size;
                Vector2 b = (vertices[i + 1] - vertices[0]) / size;
                float determinant = a.x * b.y - a.y * b.x;
                if (Mathf.Abs(determinant) < 0.000001f)
                    continue;

                Vector2 uvA = uv[i] - uv[0];
                Vector2 uvB = uv[i + 1] - uv[0];
                axisX = (uvA * b.y - uvB * a.y) / determinant;
                axisY = (uvB * a.x - uvA * b.x) / determinant;
                origin = uv[0] - axisX * first.x - axisY * first.y;
                return true;
            }

            return false;
        }
    }
}
