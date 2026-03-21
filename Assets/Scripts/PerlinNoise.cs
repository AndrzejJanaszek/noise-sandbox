using UnityEngine;

public class PerlinNoise : MonoBehaviour
{
    public int gridSize = 10;
    private int prevGridSize = 0;
    public int textureSize = 20;
    private int prevTextureSize = 0;

    private float[,] grid;
    private Texture2D texture;
    public Renderer targetRenderer;

    [SerializeField]
    public bool filterMode = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prevTextureSize = textureSize;
        prevGridSize = gridSize;

        grid = new float[gridSize, gridSize];
        texture = new Texture2D(textureSize, textureSize);
        texture.filterMode = FilterMode.Point;

        // generowanie wartości
        GenerateAndRender();

        targetRenderer.material.mainTexture = texture;
    }

    private void Update()
    {
        if (gridSize > 0 && gridSize != prevGridSize)
        {
            prevGridSize = gridSize;
            grid = new float[gridSize, gridSize];
            GenerateAndRender();
        }

        if (textureSize > 0 && textureSize != prevTextureSize)
        {
            prevTextureSize = textureSize;
            texture = new Texture2D(textureSize, textureSize);
            UpdateTexture();
            targetRenderer.material.mainTexture = texture;
        }

        if (filterMode)
        {
            texture.filterMode = FilterMode.Point;
        }
        else
        {
            texture.filterMode = FilterMode.Bilinear;
        }

        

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
        float detJ = (float)gridSize / (float)textureSize;
        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                float gx = x * detJ;
                float gy = y * detJ;
                
                int gx0 = Mathf.FloorToInt(gx);
                int gy0 = Mathf.FloorToInt(gy);
                int gx1 = Mathf.Min( gx0 + 1, gridSize-1);
                int gy1 = Mathf.Min( gy0 + 1, gridSize-1);

                float prcX = gx - (float)gx0;
                float prcY = gy - (float)gy0;

                float v = Mathf.Lerp(
                    Mathf.Lerp( grid[gx0, gy0], grid[gx1, gy0], prcX ), // top lerp
                    Mathf.Lerp( grid[gx0, gy1], grid[gx1, gy1], prcX ), // down lerp
                    prcY);

                Color c = new Color(v, v, v); // grayscale
                texture.SetPixel(x, y, c);
            }
        }

        texture.Apply();
    }
}
