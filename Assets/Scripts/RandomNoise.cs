using System;
using UnityEngine;

public class RandomNoise : MonoBehaviour
{
    public int gridSize = 10;

    private float[,] grid;
    private Texture2D texture;
    public Renderer targetRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = new float[gridSize, gridSize];

        // generowanie wartości
        GenerateNoise();

        texture = new Texture2D(gridSize, gridSize);
        texture.filterMode = FilterMode.Point;

        UpdateTexture();

        targetRenderer.material.mainTexture = texture;
    }

    [ContextMenu("Generate Noise")]
    void GenerateAndRender()
    {
        GenerateNoise();
        UpdateTexture();
    }

    void GenerateNoise()
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                float value = UnityEngine.Random.Range(0.0f, 1.0f);
                grid[x, y] = value;
            }
        }
    }

    void UpdateTexture()
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                float v = grid[x, y];
                Color c = new Color(v, v, v); // grayscale
                texture.SetPixel(x, y, c);
            }
        }

        texture.Apply();
    }
}
