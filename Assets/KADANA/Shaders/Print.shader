Shader "Kadana/Print" {
Properties {
 _Color("Pigment",Color)=(1,1,1,1)
 _Paper("Grain",2D)="white"{}
 _Mode("Technique",Float)=0
 _Edge("Edge",Float)=0
 _Glow("Emission",Float)=0
}
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;
 float _Mode,_Edge,_Glow;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float fog:TEXCOORD2;float3 local:TEXCOORD3;};
 V vert(float4 p:POSITION,float3 n:NORMAL){
 V o;o.p=TransformObjectToWorld(p.xyz);o.n=TransformObjectToWorldNormal(n);
 o.pos=TransformWorldToHClip(o.p);o.fog=ComputeFogFactor(o.pos.z);o.local=p.xyz;return o;
 }
 half4 frag(V i):SV_Target{
 float3 n=normalize(i.n),v=GetWorldSpaceNormalizeViewDir(i.p);
 Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
 float a=saturate(dot(n,l.direction)*.69+.31)*l.shadowAttenuation;
 float2 uv=abs(n.y)>.65?i.p.xz:(abs(n.x)>.65?i.p.zy:i.p.xy);
 float grain=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,uv*.32).r;
 float3 c=_Color.rgb;
 float3 lit=c*(SampleSH(n)+l.color*a*.66);
 float3 q=abs(i.local);if(max(q.x,max(q.y,q.z))>.51)q=0;float border=max(min(q.x,q.y),min(q.z,max(q.x,q.y)));
 float edge=max(step(.5-_Edge*.009,border),step(abs(dot(n,v)),.16*_Edge));
 if(_Mode==1) lit=c*lerp(float3(.32,.26,.55),l.color*.83,step(.47,a))+.055*step(.85,a);
 if(_Mode==2){
 float brush=frac((uv.x+uv.y*.34)*5+grain*.65);
 lit=c*lerp(.045,1.,step(.42,a+grain*.27+brush*.17));
 }
 if(_Mode==3)lit=c*(.32+floor(a*4)*.23)*(.64+grain*.69);
 if(_Mode==4)lit=c*(.23+l.color*.7*saturate(dot(normalize(cross(ddy(i.p),ddx(i.p))),l.direction)*.6+.4))+float3(.06,.02,.09)*(1-a);
 if(_Mode==5)lit=c*lerp(.09,1.,step(.55,a+length(frac(uv*9)-.5)*.56));
 lit=lerp(lit,float3(.012,.008,.022),saturate(edge*_Edge))+c*_Glow;
 return half4(MixFog(lit,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
}
}

