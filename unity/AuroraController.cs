using UnityEngine;
using UnityEngine.VFX;

public class AuroraController : MonoBehaviour
{
    [Header("Configuración de la GPU")]
    public ComputeShader auroraCompute;
    public VisualEffect auroraVisualEffect;

    // Dos buffers independientes para no romper tu VFX Graph
    private GraphicsBuffer positionBuffer;
    private GraphicsBuffer velocityBuffer;

    private const int totalParticulas = 500000;
    private int kernelIndex;

    void Start()
    {
        if (auroraCompute == null) return;

        // 1. Encontrar el punto de entrada del shader
        kernelIndex = auroraCompute.FindKernel("CSMain");

        // 2. Crear ambos buffers en la GPU (3 floats por vector = 12 bytes por elemento)
        positionBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, totalParticulas, sizeof(float) * 3);
        velocityBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, totalParticulas, sizeof(float) * 3);

        // 3. Conectar SOLO el buffer de posiciones a tu VFX Graph (con el nombre de tu Blackboard)
        if (auroraVisualEffect != null)
        {
            auroraVisualEffect.SetGraphicsBuffer("ParticleInputBuffer", positionBuffer);
            auroraVisualEffect.SetInt("TotalParticles", totalParticulas);
        }
    }

    void Update()
    {
        if (auroraCompute == null || positionBuffer == null || velocityBuffer == null) return;

        // 4. Pasar las variables de tiempo físicas al Compute Shader continuamente
        auroraCompute.SetFloat("_Time", Time.time);
        auroraCompute.SetFloat("_DeltaTime", Time.deltaTime); // Vital para que la física avance al ritmo real

        // 5. Vincular ambos buffers al Compute Shader para el cálculo físico
        auroraCompute.SetBuffer(kernelIndex, "positionBuffer", positionBuffer);
        auroraCompute.SetBuffer(kernelIndex, "velocityBuffer", velocityBuffer);

        // 6. Ejecutar el cálculo masivo en la GPU
        auroraCompute.Dispatch(kernelIndex, totalParticulas / 64, 1, 1);
    }

    void OnDestroy()
    {
        // Liberar de forma segura la memoria de la tarjeta gráfica al cerrar el juego
        if (positionBuffer != null) positionBuffer.Release();
        if (velocityBuffer != null) velocityBuffer.Release();
    }
}