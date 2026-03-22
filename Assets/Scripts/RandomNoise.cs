using System;
using UnityEngine;

public class RandomNoise : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool syncSizes = false;
    [SerializeField] private bool filterModePoint = true;

    [SerializeField] private int gridSize = 10;
    [SerializeField] private int textureSize = 10;

    private int prevGridSize;
    private int prevTextureSize;

    private float[,] grid;
    private Texture2D texture;
    public Renderer targetRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeAndGenerate();
    }

    private void Update()
    {
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && !gameObject.activeInHierarchy) return;

        if (gridSize != prevGridSize)
        {
            HandleSizeChange(gridSize);
            //InitializeAndGenerate();
        }
        else if (textureSize != prevTextureSize)
        {
            HandleSizeChange(textureSize);
            //UpdateTexture();
        }
        else if (texture != null)
        {
            texture.filterMode = filterModePoint ? FilterMode.Point : FilterMode.Bilinear;
        }

        if (gridSize != prevGridSize)
        {
            InitializeAndGenerate();
        }
        else if (textureSize != prevTextureSize)
        {
            UpdateTexture();
        }

        prevGridSize = gridSize;
        prevTextureSize = textureSize;
    }

    void HandleSizeChange(int value)
    {
        if(gridSize < 1) gridSize = 1;
        if(textureSize < 1) textureSize = 1;

        if (syncSizes && value > 0)
        {
            gridSize = textureSize = value;
        }
    }

    [ContextMenu("Generate Noise")]
    private void InitializeAndGenerate()
    {
        if (targetRenderer == null) return;

        grid = new float[gridSize, gridSize];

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
        if (texture == null || texture.width != textureSize)
        {
            if(texture != null) DestroyImmediate(texture);

            texture = new Texture2D(textureSize, textureSize);

            if (Application.isPlaying)
                targetRenderer.material.mainTexture = texture;
            else
                targetRenderer.sharedMaterial.mainTexture = texture;
        }

        texture.filterMode = filterModePoint ? FilterMode.Point : FilterMode.Bilinear;

        float detJ = (float)gridSize / (float)textureSize;
        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                float gx = x * detJ;
                float gy = y * detJ;

                int gx0 = Mathf.FloorToInt(gx);
                int gy0 = Mathf.FloorToInt(gy);
                int gx1 = Mathf.Min(gx0 + 1, gridSize - 1);
                int gy1 = Mathf.Min(gy0 + 1, gridSize - 1);

                float prcX = gx - (float)gx0;
                float prcY = gy - (float)gy0;

                float v = Mathf.Lerp(
                    Mathf.Lerp(grid[gx0, gy0], grid[gx1, gy0], prcX), // top lerp
                    Mathf.Lerp(grid[gx0, gy1], grid[gx1, gy1], prcX), // down lerp
                    prcY);

                Color c = new Color(v, v, v); // grayscale
                texture.SetPixel(x, y, c);
            }
        }

        texture.Apply();
    }
}
