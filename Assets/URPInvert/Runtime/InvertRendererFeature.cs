using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace URPInvert
{
    public sealed class InvertRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] Shader shader;
        [SerializeField] RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;

        InvertRenderPass pass;

        public override void Create()
        {
            pass = new InvertRenderPass
            {
                renderPassEvent = renderPassEvent,
                Shader = shader
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            renderer.EnqueuePass(pass);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pass.Dispose();
            }
        }
    }
}