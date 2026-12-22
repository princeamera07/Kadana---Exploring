#ifndef KADANA_TEXEL_SURFACE
#define KADANA_TEXEL_SURFACE
TEXTURE2D(_Tile);
SAMPLER(sampler_Tile);

// Map a 64x64 tile in metres along the mesh's local axes. This also works
// on the combined scenery, which has its vertices in district space.
float2 KTileUV(float3 obj,float3 nWS,float role,out float2 cell){
    float3 axis=abs(mul(nWS,(float3x3)unity_ObjectToWorld));
    float3 scale=float3(length(unity_ObjectToWorld._m00_m10_m20),
                        length(unity_ObjectToWorld._m01_m11_m21),
                        length(unity_ObjectToWorld._m02_m12_m22));
    axis/=max(scale,.0001);
    float3 p=obj*scale;
    float2 plane=axis.y>=max(axis.x,axis.z)?p.xz:(axis.x>axis.z?p.zy:p.xy);
    float density=role<5?14:role<8?38:role<12?104:14;
    if(role<5 && max(scale.x,max(scale.y,scale.z))<.75) density=76;
    float2 st=plane*density;
    cell=floor(st);
    return st/64.;
}

float3 KPaint(float3 col,float3 data,float3 accent,float role){
    // Reduce the palette locally while retaining the original lighting bands.
    float relief=lerp(.32,1.68,data.r);
    float3 shade=lerp(col*float3(.68,.70,.87),col,saturate(relief));
    float3 paint=shade*relief+data.g*float3(.31,.31,.28);
    paint=lerp(paint,accent,data.b*.44);
    return max(paint,0);
}
#endif
