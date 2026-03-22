using UnityEngine;

public class ComputeShaderScript : MonoBehaviour
{
    public ComputeShader shader;
    public Renderer targetRenderer;

    RenderTexture texture;

    void Start()
    {
        int size = 8;

        texture = new RenderTexture(size, size, 0);
        texture.enableRandomWrite = true;
        texture.Create();

        int kernel = shader.FindKernel("CSMain");

        shader.SetTexture(kernel, "Result", texture);

        shader.Dispatch(kernel, size / 8, size / 8, 1);

        //texture.filterMode = FilterMode.Point;
        targetRenderer.material.mainTexture = texture;
    }
}
