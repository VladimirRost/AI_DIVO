using UnityEngine;
using UnityEngine.Rendering;

public class PrintRP : MonoBehaviour
{
    void Start()
    {
        Debug.Log(GraphicsSettings.currentRenderPipeline);
        Debug.Log(QualitySettings.names[QualitySettings.GetQualityLevel()]);
    }
}