using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
namespace Kadana {
// Enqueued only on the lab camera. Other scenes retain the original renderer.
sealed class ImpressionPass : ScriptableRenderPass {
 public Material ink;
 public ImpressionPass(){
    requiresIntermediateTexture=true;renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing;
    ConfigureInput(ScriptableRenderPassInput.Depth|ScriptableRenderPassInput.Normal);
 }
 public override void RecordRenderGraph(RenderGraph graph,ContextContainer context){
    var data=context.Get<UniversalResourceData>();
    if(data.isActiveTargetBackBuffer)return;
    var src=data.activeColorTexture;
    var desc=graph.GetTextureDesc(src);desc.name="Kadana contours";desc.clearBuffer=false;
    var dst=graph.CreateTexture(desc);
    graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(src,dst,ink,0),passName:"Kadana contours");
    data.cameraColor=dst;
 }
}
public partial class Lab {
 ImpressionPass impression;
 bool gray,reduced;
 float flashTime;
 void AttachPrint(){
    impression=new ImpressionPass();RenderPipelineManager.beginCameraRendering+=DrawPrint;
 }
 void DrawPrint(ScriptableRenderContext ctx,Camera camera){
    if(camera!=cam||!art)return;
    var m=impression.ink=art.Current.print;
    m.SetFloat("_Width",art.outline);m.SetFloat("_Comic",art.IsInk?0:1);
    m.SetFloat("_Gray",gray?1:0);m.SetFloat("_Impact",reduced?0:Mathf.Clamp01(flashTime*23)*.61f);
    m.SetFloat("_Speed",lines?Mathf.Clamp01((velocity.magnitude-7)*.09f+(dashTime>0?.86f:0)+impulse*.67f):0);
    m.SetVector("_Focus",new Vector4(.5f+Vector3.Dot(transform.right,velocity)*.014f,.51f,0,0));
    Shader.SetGlobalFloat("_LabClock",clock);Shader.SetGlobalFloat("_Fever",streak>=10?1:0);
    cam.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(impression);
 }
 void DetachPrint(){RenderPipelineManager.beginCameraRendering-=DrawPrint;}
}
}
