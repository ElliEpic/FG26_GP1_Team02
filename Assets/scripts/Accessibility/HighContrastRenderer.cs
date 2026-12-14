using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

// Based on Unity's example for drawing objects using Render Graph:
// https://docs.unity.com/en-us/engine/6000.6/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/draw-objects-in-a-pass
namespace Game.Accessibility
{
    public class HighContrastRenderer : ScriptableRendererFeature
    {
        public enum HighlightQueue
        {
            All,
            Opaque,
            Transparent
        }
        
        [SerializeField] private Material highlightMaterial;
        [SerializeField] private RenderingLayerMask renderingLayer;
        [SerializeField] private HighlightQueue renderQueue;
        
        private HighlightPass highlightPass;

        public override void Create()
        {
            highlightPass = new HighlightPass(highlightMaterial, renderingLayer, renderQueue);
            highlightPass.renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            // Only highlight objects when high contrast is enabled.
            if (AccessibilityManager.Instance != null && AccessibilityManager.Instance.HighContrast && highlightMaterial != null && renderingData.cameraData.cameraType == CameraType.Game)
            {
                renderer.EnqueuePass(highlightPass);
            }
        }

        private class HighlightPass : ScriptableRenderPass
        {
            private Material material;
            private RenderingLayerMask renderingLayer;
            private HighlightQueue renderQueue;

            public HighlightPass(Material material, RenderingLayerMask renderingLayer, HighlightQueue renderQueue)
            {
                this.material = material;
                this.renderingLayer = renderingLayer;
                this.renderQueue = renderQueue;
            }

            private class PassData
            {
                public RendererListHandle objectsToDraw;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                // Get the current camera and rendering information.
                UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
                UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
                UniversalResourceData resources = frameData.Get<UniversalResourceData>();

                // Select objects on the accessibility rendering layer.
                FilteringSettings filter = new FilteringSettings(RenderQueueRange.all);
                filter.renderingLayerMask = renderingLayer.value;
                
                // Filter objects based on their original material's render queue.
                if (renderQueue == HighlightQueue.Opaque)
                {
                    filter.renderQueueRange = RenderQueueRange.opaque;
                }
                else if (renderQueue == HighlightQueue.Transparent)
                {
                    filter.renderQueueRange = RenderQueueRange.transparent;
                }

                // Draw the selected objects using the highlight material.
                ShaderTagId shaderTag = new ShaderTagId("UniversalForward");
                SortingSettings sortingSettings = new SortingSettings(cameraData.camera);
                
                // Draw transparent objects in the correct order.
                if (renderQueue == HighlightQueue.Transparent)
                {
                    sortingSettings.criteria = SortingCriteria.CommonTransparent;
                }

                DrawingSettings drawingSettings = new DrawingSettings(shaderTag, sortingSettings);
                drawingSettings.overrideMaterial = material;

                RendererListParams objects = new RendererListParams(renderingData.cullResults, drawingSettings, filter);

                using var builder = renderGraph.AddRasterRenderPass<PassData>("High Contrast", out var passData);

                passData.objectsToDraw = renderGraph.CreateRendererList(objects);
                builder.UseRendererList(passData.objectsToDraw);

                // Keep the existing camera image and depth information.
                builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
                builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.ReadWrite);

                builder.SetRenderFunc<PassData>(DrawObjects);
            }

            private static void DrawObjects(PassData passData, RasterGraphContext context)
            {
                context.cmd.DrawRendererList(passData.objectsToDraw);
            }
        }
    }
}