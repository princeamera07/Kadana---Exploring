Shader "Kadana/Horizon" {
Properties {_Comic("Comic",Float)=0 _Paper("Fibre",2D)="gray"{}}
SubShader { Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
Cull Off ZWrite Off
Pass{
HLSLPROGRAM
#pragma vertex vert
#pragma shader_feature_local_fragment _ KADANA_TEXELS
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float _Comic,_LabClock;
TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;};
V vert(float3 p:POSITION){V o;o.pos=TransformObjectToHClip(p);o.p=p;return o;}
half4 frag(V i):SV_Target{
 float3 p=normalize(i.p);
 float2 q=float2(atan2(p.x,p.z),p.y);
 float2 uv=q*float2(.93,2.8)+float2(.011*_LabClock,0);
 #if defined(KADANA_TEXELS)
 float2 grid=float2(124,352);
 uv=(floor(uv*grid)+.5)/grid;
 q=(floor(q*120.)+.5)/120.;
 #endif
 float grain=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,uv).r;
 float3 sky=lerp(float3(1,.87,.62),float3(.41,.68,.64),smoothstep(.08,.84,q.y));
 float2 d=frac(uv)-.5;
 float h=length(d*float2(1,1.4));
 float wave=sin(atan2(d.y,d.x)+h*28+grain*.93);
 float curl=smoothstep(.61,.91,wave)*smoothstep(.45,.16,h);
 float disk=length(q-float2(-.116,.248));
 sky=lerp(sky,float3(.88,.065,.018),1-smoothstep(.088,.095,disk+grain*.009));
 sky=lerp(sky,float3(1,.96,.79),saturate(curl+smoothstep(.55,.75,grain)));
 if(_Comic>.5){
    sky=lerp(float3(.1,.73,1),float3(.014,.19,.81),saturate(p.y*1.8));
    float cloud=abs(d.y-.19*d.x)+abs(d.x)*.31;
    sky=lerp(sky,float3(.63,.82,1),1-step(.19,cloud));
    sky=lerp(sky,float3(1,.98,.87),1-step(.13,cloud));
 }
 #if defined(KADANA_TEXELS)
 sky=round(sky*21.)/21.;
 #endif
 return half4(sky,1);
}
ENDHLSL
}}}
