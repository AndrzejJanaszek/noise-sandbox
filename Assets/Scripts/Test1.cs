using UnityEngine;

public class Test1 : MonoBehaviour
{
    public int width = 2;
    public int height = 2;

    private float[,] grid;
    private Texture2D texture;
    public Renderer targetRenderer;

    void Start()
    {
        grid = new float[width, height];

        // przykładowe wartości
        grid[0, 0] = 0f;
        grid[1, 0] = 0.3f;
        grid[0, 1] = 0.7f;
        grid[1, 1] = 1f;

        texture = new Texture2D(width, height);
        texture.filterMode = FilterMode.Point;

        UpdateTexture();

        targetRenderer.material.mainTexture = texture;
    }

    void UpdateTexture()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float v = grid[x, y];
                Color c = new Color(v, v, v); // grayscale
                texture.SetPixel(x, y, c);
            }
        }

        texture.Apply();
    }
}
