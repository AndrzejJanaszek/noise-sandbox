using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PerlinNoise : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool syncSizes = false;
    [SerializeField] private bool filterModePoint = true;

    [SerializeField] public int gridSize = 10;
    [SerializeField] public int textureSize = 10;
    private int prevGridSize;
    private int prevTextureSize;

    Vector2[,] vectorGrid;
    //float[,] valueGrid;

    Texture2D texture;
    public Renderer targetRenderer;

    private void Start()
    {
        GenerateNoise();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && !gameObject.activeInHierarchy) return;

        if (gridSize != prevGridSize)
        {
            HandleSizeChange(gridSize);
        }
        else if (textureSize != prevTextureSize)
        {
            HandleSizeChange(textureSize);
        }
        else if (texture != null)
        {
            texture.filterMode = filterModePoint ? FilterMode.Point : FilterMode.Bilinear;
        }

        if (gridSize != prevGridSize)
        {
            GenerateNoise();
        }
        else if (textureSize != prevTextureSize)
        {
            GenerateTexture();
        }

        prevGridSize = gridSize;
        prevTextureSize = textureSize;
    }
    void HandleSizeChange(int value)
    {
        if (gridSize < 1) gridSize = 1;
        if (textureSize < 1) textureSize = 1;

        if (syncSizes && value > 0)
        {
            gridSize = textureSize = value;
        }
    }

    [ContextMenu("Generate Noise")]
    void GenerateNoise()
    {
        if (targetRenderer == null) return;

        vectorGrid = new Vector2[gridSize, gridSize];
        //valueGrid = new float[textureSize, textureSize];

        GenerateGradients();
        GenerateTexture();
    }

    void GenerateGradients()
    {
        // generate gradient vectors
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                vectorGrid[x, y] = new Vector2(
                    Random.Range(-1.0f, 1.0f),
                    Random.Range(-1.0f, 1.0f)).normalized;
            }
        }
    }

    float SmoothF(float t)
    {
        return t * t * t * (t * (t * 6 - 15) + 10);
    }

    void GenerateTexture()
    {
        // Prepare texture
        if (texture == null || texture.width != textureSize)
        {
            if (texture != null) DestroyImmediate(texture);

            texture = new Texture2D(textureSize, textureSize);

            if (Application.isPlaying)
                targetRenderer.material.mainTexture = texture;
            else
                targetRenderer.sharedMaterial.mainTexture = texture;
        }

        texture.filterMode = filterModePoint ? FilterMode.Point : FilterMode.Bilinear;

        // ################
        // # Perlin Noise #
        // ################
        float detJ = (float)(gridSize - 1) / (float)textureSize;
        // calculate texture values
        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                // point cordinates in GridCordinateSystem
                float u = x * detJ;
                float v = y * detJ;

                // Cell vertices cordinates
                int gx0 = Mathf.FloorToInt(u);
                int gy0 = Mathf.FloorToInt(v);
                int gx1 = Mathf.Min(gx0 + 1, gridSize - 1);
                int gy1 = Mathf.Min(gy0 + 1, gridSize - 1);

                Vector2 point = new Vector2(u, v);

                // direction vectors form each cell vertex
                Vector2 dir1 = point - new Vector2(gx0, gy0);
                Vector2 dir2 = point - new Vector2(gx1, gy0);
                Vector2 dir3 = point - new Vector2(gx0, gy1);
                Vector2 dir4 = point - new Vector2(gx1, gy1);

                // dot products
                float v1 = Vector2.Dot(dir1, vectorGrid[gx0, gy0]);
                float v2 = Vector2.Dot(dir2, vectorGrid[gx1, gy0]);
                float v3 = Vector2.Dot(dir3, vectorGrid[gx0, gy1]);
                float v4 = Vector2.Dot(dir4, vectorGrid[gx1, gy1]);

                // tmp
                float tx = SmoothF(u - (float)gx0);
                float ty = SmoothF(v - (float)gy0);

                
                float value = Mathf.Lerp(
                     Mathf.Lerp(v1, v2, tx), 
                     Mathf.Lerp(v3, v4, tx), 
                     ty);

                value = (value + 1) / 2.0f;
                //valueGrid[x, y] = value;

                Color c = new Color(value, value, value);
                texture.SetPixel(x, y, c);

                // display grid
                //if (u == gx0 || v == gy0)
                //{
                //    texture.SetPixel(x, y, Color.red);
                //}
            }
        }

        texture.Apply();
    }
}
