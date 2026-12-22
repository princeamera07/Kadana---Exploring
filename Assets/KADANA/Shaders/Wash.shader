Shader "Kadana/Wash" {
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
 float3 wash=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,uv*.225).rgb;
 float brush=SAMPLE_TEXTURE2D(_Paper,sampler_Paper,uv*float2(.12,.74)).b;
 float stroke=wash.r*.48+wash.g*.16+brush*.36;
 #if defined(KADANA_TEXELS)
 stroke=round(stroke*5.)*.2;
 brush=round(brush*4.)*.25;
 #endif
 float band=a+.64*(stroke-.5);
 float bleed=smoothstep(.38,.48,band);
 col=c*lerp(float3(.43,.52,.58),float3(1.07,1.02,.93),bleed)*(.64+stroke*.77);
 col=lerp(col,float3(.018,.014,.018),.29*(1-smoothstep(.005,.055,abs(band-.395))));
 col*=.63+.37*smoothstep(.18,.33,stroke);
 col=lerp(col,float3(.014,.011,.014),smoothstep(.72,.94,rim+stroke*.16));
 if(_Kind==1)col*=.56+smoothstep(.24,.57,brush)*.56;
 if(_Kind==8||_Kind==9)col=lerp(col,float3(1,.53,.045),_Fever*smoothstep(.71,.95,sin(uv.y*9+brush*6-_LabClock*9)));
 col*=lerp(.74,1.1,saturate(length(l.color)*.34));
 if(_Kind==7||_Kind==11)col=c*(1.5+_Fever*.65);
 #if defined(KADANA_TEXELS)
 col=KPaint(col,tile,float3(.82,.25,.028),_Kind);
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
