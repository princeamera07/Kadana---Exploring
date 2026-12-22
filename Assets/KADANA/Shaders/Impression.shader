Shader "Kadana/Impression" {
Properties {_Paper("Grain",2D)="gray"{}}
SubShader {Tags{"RenderPipeline"="UniversalPipeline"}
Pass { ZWrite Off Cull Off ZTest Always
HLSLPROGRAM
#pragma vertex Vert
#pragma fragment Frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
TEXTURE2D(_Paper);SAMPLER(sampler_Paper);
float _Comic,_Gray,_Width,_Impact,_Speed,_LabClock;
float2 _Focus;
float edgeAt(float2 uv,float d,float3 n){
 float z=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
 float3 m=SampleSceneNormals(uv);
 return max(smoothstep(.035,.105,abs(z-d)/max(.22,d)),.64*smoothstep(.58,1.17,length(m-n)));
}
half4 Frag(Varyings i):SV_Target{
 float2 uv=i.texcoord,px=_BlitTexture_TexelSize.xy;
 float3 c=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv).rgb;
 float3 paper=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,i.positionCS.xy/310).rgb;
 float z=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
 float3 n=SampleSceneNormals(uv);
 float2 r=px*_Width*lerp(.34+paper.r*1.9+paper.b*.6,1.14,_Comic)*clamp(1.38-z*.035,.52,1.31);
 float e=max(max(edgeAt(uv+float2(r.x,0),z,n),edgeAt(uv-float2(r.x,0),z,n)),
             max(edgeAt(uv+float2(0,r.y),z,n),edgeAt(uv-float2(0,r.y),z,n)));
 if(_Comic<.5){
    float2 offset=(paper.bg-.5)*px*5;
    float3 bleed=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+offset).rgb;
    c=lerp(c,bleed,.31)*(.83+.32*paper.g);
    c+=float3(.03,.021,.009)*paper.r;
    e*=smoothstep(.06,.47,paper.b+.16*paper.g);
 }
 c=lerp(c,float3(.006,.004,.011),saturate(e)*step(.01,_Width));
 float2 q=uv-_Focus;float theta=atan2(q.y,q.x+.00001);
 float speedLine=step(.955,sin(theta*79+sin(theta*31)*12))*smoothstep(.31,.72,length(q)+.11*sin(theta*53+_LabClock*19));
 c=lerp(c,lerp(float3(.024,.012,.014),float3(1,1,.88),_Comic),speedLine*_Speed*.84);
 float y=dot(c,float3(.2126,.7152,.0722));
 float3 printFrame=lerp(float3(.018,.01,.016),lerp(float3(.96,.82,.58),float3(1,.99,.71),_Comic),step(.24,y+speedLine*.14));
 c=lerp(c,printFrame,_Impact);
 return half4(lerp(c,dot(c,float3(.2126,.7152,.0722)).xxx,_Gray),1);
}
ENDHLSL
}}}
