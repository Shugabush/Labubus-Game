using UnityEngine;
using UnityEngine.Rendering;

namespace Shugabrush.Rendering
{
    public interface ICamera
    {
        public void PreRender(ScriptableRenderContext context, Camera camera);
        public void PostRender(ScriptableRenderContext context, Camera camera);

        public delegate void OnRender(ScriptableRenderContext context, Camera camera);

        public OnRender OnPreRender { get; set; }
        public OnRender OnPostRender { get; set; }
    }
}