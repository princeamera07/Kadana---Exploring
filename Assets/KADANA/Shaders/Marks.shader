Shader "Kadana/Marks" {
Properties {_Tint("Tint",Color)=(1,1,1,1) _Paper("Fibre",2D)="gray"{} _Comic("Comic",Float)=0 _Form("Stamp",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -1,-1
HLSLPROGRAM
#pragma vertex vert
#pragma shader_feature_local_fragment _ KADANA_TEXELS
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
float4 _Tint;float _Comic,_Form,_LabClock;
struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
V vert(float4 p:POSITION,float2 uv:TEXCOORD0,float4 color:COLOR){
 V o;o.pos=TransformObjectToHClip(p.xyz);o.uv=uv;o.c=color*_Tint;return o;
}
half4 frag(V i):SV_Target{
 #if defined(KADANA_TEXELS)
 // Quantize in the local ribbon or sprite, keeping its motion continuous.
 float2 grid=_Form==0?float2(40,14):_Form==7?float2(18,6):_Form<4?float2(40,40):float2(12,12);
 i.uv=(floor(saturate(i.uv)*grid)+.5)/grid;
 #endif
 float2 q=i.uv*2-1;float a=atan2(q.y,q.x+.00001),r=length(q);
 float3 grain=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,i.uv*1.7).rgb;
 float jitter=grain.r*.2+grain.g*.06;
 float spike=pow(abs(sin(a*6+sin(3*a)*.6)),9);
 float ray=abs(frac(a*1.91+.18)-.5);
 float alpha=1;float3 c=i.c.rgb;
 if(_Form==0){ // edge ribbon
    float h=abs(q.y);
    if(_Comic>.5){
       alpha=1-step(.94,h);c=lerp(c,float3(1,1,.95),step(.28,q.y));
       c*=1-.88*step(.84,h);alpha*=1-step(.03,abs(q.y+.39));
    }else{
       float bristle=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,float2(i.uv.x*.55,i.uv.y*2)).b;
       alpha=smoothstep(.11,.36,bristle)*smoothstep(1.08,.59,h+.25*grain.g);
       c=lerp(c,float3(.82,.051,.019),smoothstep(.37,.54,q.y+bristle*.16));
    }
 }else if(_Form==1){ // contact rosette
    float s=_Comic>.5?.22+.73*spike:.1+jitter+.64*pow(abs(sin(9*a+grain.r*1.85)),6)*grain.b;
    alpha=step(r,s);
    if(_Comic>.5)c=r>s*.78?float3(.008,.005,.022):(r<s*.49?float3(1,1,.96):c);
    else alpha*=smoothstep(.1,.33,grain.b);
 }else if(_Form==2){ // impact perimeter
    float dist=_Comic>.5?r*cos(frac(a*1.91+.5)*.524-.262):r+jitter*.74;
    alpha=1-smoothstep(.055,.081,abs(dist-.83));
    if(_Comic>.5){alpha+=.75*step(abs(dist-.68),.014);c=lerp(c,float3(1,1,1),step(.86,dist));}
    else alpha*=smoothstep(.14,.49,grain.b);
 }else if(_Form==3){ // spreading fissures
    float branchWidth=abs(frac(a*1.43+.22*sin(25*r+a)+.13*sin(r*52))-.5);
    alpha=step(branchWidth,.13*(1-r))*step(r,.68+.22*sin(13*a))*step(.12,r);
 }else if(_Form==4){ // chips, spatters
    alpha=_Comic>.5?step(abs(q.x),.41*(1-q.y)):step(dot(q,q),.14+jitter+.19*sin(5*a+grain.r*3));
 }else if(_Form==5){
    float h=max(abs(q.x),abs(q.y));alpha=_Comic>.5?step(h,.89)*step(.46,h):step(abs(q.x+jitter),.4*(1-q.y))*step(.16,grain.b);
 }else if(_Form==6){
    float f=r+.17*sin(a*6)+.09*cos(9*a);
    alpha=_Comic>.5?step(f,.73):smoothstep(.92,.27,f+jitter);
    c*=f>.63?.46:1.;
 }else{
    float taper=sin(saturate(i.uv.x)*3.14159);
    alpha=step(abs(q.y),taper*(_Comic>.5?.75:grain.b))*smoothstep(.01,.12,taper);
 }
 #if defined(KADANA_TEXELS)
 alpha=round(saturate(alpha)*4.)*.25;
 c=round(c*24.)/24.;
 #endif
 clip(alpha-.01);return half4(c,saturate(alpha)*i.c.a);
}
ENDHLSL
}}}
