using UnityEngine;

public static class ShapeDistance
{
    private static readonly Vector2[] HexagonNormals = CreateHexagonNormals();

    public static float Get(GuardShape shape, Vector2 p)
    {
        switch (shape)
        {
            case GuardShape.Circle:
                return p.magnitude - 0.9f;

            case GuardShape.Diamond:
                return (Mathf.Abs(p.x) + Mathf.Abs(p.y) - 0.98f) * 0.70710678f;

            case GuardShape.Triangle:
                return Triangle(p);

            case GuardShape.Capsule:
                return Capsule(p);

            case GuardShape.Hexagon:
                return Hexagon(p);

            default:
                return Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) - 0.85f;
        }
    }

    private static float Triangle(Vector2 p)
    {
        float y = p.y + 0.25f;

        float bottom = -y;
        float right = 0.8660254f * p.x + 0.5f * y;
        float left = -0.8660254f * p.x + 0.5f * y;

        return Mathf.Max(bottom, Mathf.Max(right, left)) - 0.5f;
    }

    private static float Capsule(Vector2 p)
    {
        float y = Mathf.Max(Mathf.Abs(p.y) - 0.35f, 0f);
        return Mathf.Sqrt(p.x * p.x + y * y) - 0.55f;
    }

    private static float Hexagon(Vector2 p)
    {
        float distance = float.MinValue;

        foreach (Vector2 normal in HexagonNormals)
        {
            distance = Mathf.Max(distance, Vector2.Dot(normal, p));
        }

        return distance - 0.85f;
    }

    private static Vector2[] CreateHexagonNormals()
    {
        Vector2[] normals = new Vector2[6];

        for (int i = 0; i < normals.Length; i++)
        {
            float angle = i * Mathf.PI / 3f;
            normals[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        return normals;
    }
}