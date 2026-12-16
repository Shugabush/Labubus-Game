using UnityEngine;
using UnityEngine.Rendering;

namespace Shugabrush.Rendering
{
    [System.Serializable]
    public class CameraData
    {
        readonly ICamera[] components;

        public CameraData(ICamera[] components)
        {
            this.components = components;
        }

        public void PreRender(ScriptableRenderContext context, Camera camera)
        {
            foreach (ICamera component in components)
            {
                component.PreRender(context, camera);
                component.OnPreRender?.Invoke(context, camera);
            }
        }

        public void PostRender(ScriptableRenderContext context, Camera camera)
        {
            foreach (ICamera component in components)
            {
                component.PostRender(context, camera);
                component.OnPostRender?.Invoke(context, camera);
            }
        }
    }
}