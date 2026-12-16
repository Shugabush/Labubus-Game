using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shugabrush.Rendering
{
    [AutoStaticsCleanup]
    public partial class CameraManager : MonoBehaviour
    {
        public static CameraManager Instance { get; private set; }

        // Access a collection of ICamera components on the key camera
        public static Dictionary<Camera, CameraData> cameras;

        void OnEnable()
        {
            cameras = new Dictionary<Camera, CameraData>();

#if UNITY_EDITOR
            // Make sure these methods aren't being called more than once per render
            RenderPipelineManager.beginCameraRendering -= PreRender;
            RenderPipelineManager.endCameraRendering -= PostRender;
#endif
            RenderPipelineManager.beginCameraRendering += PreRender;
            RenderPipelineManager.endCameraRendering += PostRender;

            Instance = this;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= PreRender;
            RenderPipelineManager.endCameraRendering -= PostRender;
        }

        void OnApplicationQuit()
        {
            RenderPipelineManager.beginCameraRendering -= PreRender;
            RenderPipelineManager.endCameraRendering -= PostRender;
        }

        void PreRender(ScriptableRenderContext context, Camera camera)
        {
            if (!cameras.ContainsKey(camera))
            {
                cameras.Add(camera, new CameraData(camera.GetComponents<ICamera>()));
            }

            CameraData data = cameras[camera];
            data.PreRender(context, camera);
        }

        void PostRender(ScriptableRenderContext context, Camera camera)
        {
            if (!cameras.ContainsKey(camera))
            {
                cameras.Add(camera, new CameraData(camera.GetComponents<ICamera>()));
            }

            CameraData data = cameras[camera];
            data.PostRender(context, camera);
        }
    }
}