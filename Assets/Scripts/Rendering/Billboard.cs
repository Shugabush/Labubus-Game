using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Attach this to any object you want facing each camera when it renders
/// </summary>
public class Billboard : MonoBehaviour
{
    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += RotateTowardsCamera;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= RotateTowardsCamera;
    }

    void OnDestroy()
    {
        RenderPipelineManager.beginCameraRendering -= RotateTowardsCamera;
    }

    void RotateTowardsCamera(ScriptableRenderContext context, Camera camera)
    {
        transform.rotation = Quaternion.LookRotation(camera.transform.forward);
    }
}
