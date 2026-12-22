Shader "Kadana/Panels" {
Properties {
 _Color("Pigment",Color)=(1,1,1,1)
 _Paper("Fibre",2D)="gray"{}
 _Kind("Role",Float)=0
 _Tile("Pixel tile",2D)="gray"{}
}
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma shader_feature_local_fragment _ KADANA_TEXELS
 #pragma fragment frag
 #pragma multi_compile_fog
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Paper); SAMPLER(sampler_Paper);
 #if defined(KADANA_TEXELS)
 #include "TexelSurface.hlsl"
 #endif
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;
 float _Kind;
 CBUFFER_END
 float _Fever,_LabClock;
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float fog:TEXCOORD2;float3 obj:TEXCOORD3;};
 V vert(float4 p:POSITION,float3 n:NORMAL){
 V o;o.p=TransformObjectToWorld(p.xyz);o.n=TransformObjectToWorldNormal(n);
 o.pos=TransformWorldToHClip(o.p);o.fog=ComputeFogFactor(o.pos.z);o.obj=p.xyz;return o;
 }
 half4 frag(V i):SV_Target{
 float3 n=normalize(i.n),v=GetWorldSpaceNormalizeViewDir(i.p);
 Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
 float a=saturate(dot(n,l.direction)*.58+.42)*lerp(.18,1.,l.shadowAttenuation);
 float2 uv=abs(n.y)>.65?i.p.xz:(abs(n.x)>.65?i.p.zy:i.p.xy);
 if(_Kind>=5)uv=i.obj.xy+i.obj.z*.4;
 #if defined(KADANA_TEXELS)
 float2 cell;
 float2 tileUV=KTileUV(i.obj,n,_Kind,cell);
 float3 tile=SAMPLE_TEXTURE2D(_Tile,sampler_Tile,tileUV).rgb;
 uv=(cell+.5)/16.;
 #endif
 float3 c=_Color.rgb;
 float rim=1-saturate(dot(n,v));
 float3 col;
 float3 tint=lerp(float3(.32,.33,.59),float3(.79,.84,1),step(.32,a));
 col=c*lerp(tint,float3(1.12,1.03,.93),step(.67,a));
 #if defined(KADANA_TEXELS)
 float dotMask=fmod(abs(cell.x+cell.y),2.);
 col*=1-.23*dotMask*(1-step(.4,a))*saturate(1.3-length(fwidth(tileUV)*64.));
 #else
 float2 dots=float2(i.pos.x+i.pos.y,i.pos.x-i.pos.y)/8.;
 float dotMask=1-smoothstep(.23,.34,length(frac(dots)-.5));
 col*=1-.52*dotMask*(1-step(.4,a));
 #endif
 col+=float3(.19,.49,.85)*step(.72,rim)*step(4.5,_Kind);
 col+=step(.977,dot(n,normalize(v+l.direction)))*float3(.75,.87,.92);
 if(_Kind==8||_Kind==9)col+=_Fever*step(.45,frac(uv.y*2-_LabClock*3))*float3(.08,.71,1);
 col*=lerp(.74,1.1,saturate(length(l.color)*.34));
 if(_Kind==7||_Kind==11)col=c*(1.5+_Fever*.65);
 #if defined(KADANA_TEXELS)
 col=KPaint(col,tile,float3(.03,.75,.94),_Kind);
 #endif
 return half4(MixFog(col,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 UsePass "Universal Render Pipeline/Lit/DepthNormals"
}
}
