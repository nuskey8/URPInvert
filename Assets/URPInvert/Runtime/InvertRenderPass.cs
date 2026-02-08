using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace URPInvert
{
    public sealed class InvertRenderPass : ScriptableRenderPass, IDisposable
    {
        public Shader Shader { get; set; }

        Material _material;
        Material Material
        {
            get
            {
                if (_material == null)
                {
                    _material = CoreUtils.CreateEngineMaterial(Shader);
                }
                return _material;
            }
        }

        public void Dispose()
        {
            CoreUtils.Destroy(_material);
        }

        sealed class InvertPassData
        {
            public Material Material;
            public TextureHandle SourceTexture;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var cameraData = frameData.Get<UniversalCameraData>();
            var invert = cameraData.camera.GetComponent<InvertController>();
            if (invert == null || !invert.isActiveAndEnabled) return;
            if (Shader == null) return;

            var resourceData = frameData.Get<UniversalResourceData>();
            var sourceTextureHandle = resourceData.activeColorTexture;

            var descriptor = renderGraph.GetTextureDesc(sourceTextureHandle);
            descriptor.name = "InvertColorTexture";
            descriptor.clearBuffer = false;
            descriptor.msaaSamples = MSAASamples.None;
            descriptor.depthBufferBits = 0;

            var destTextureHandle = renderGraph.CreateTexture(descriptor);

            using (var builder = renderGraph.AddRasterRenderPass<InvertPassData>("InvertColorPass", out var passData))
            {
                passData.Material = Material;
                passData.SourceTexture = sourceTextureHandle;

                builder.SetRenderAttachment(destTextureHandle, 0, AccessFlags.Write);
                builder.UseTexture(sourceTextureHandle, AccessFlags.Read);

                builder.SetRenderFunc(static (InvertPassData data, RasterGraphContext context) =>
                {
                    var cmd = context.cmd;
                    var material = data.Material;
                    var source = data.SourceTexture;
                    Blitter.BlitTexture(cmd, source, Vector2.one, material, 0);
                });
            }

            renderGraph.AddBlitPass(destTextureHandle,
                sourceTextureHandle,
                Vector2.one,
                Vector2.zero,
                passName: "BlitInvertColorTextureToCameraColor");
        }
    }
}