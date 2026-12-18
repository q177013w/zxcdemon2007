Shader "Steppe/Far bank" {
SubShader {
Tags {"RenderType"="Opaque"}
Pass {
Cull Off ZWrite On
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
#include "Altai.cginc"
struct io{float4 pos:SV_POSITION; float4 c:COLOR;};
io vert(float4 vertex:POSITION){
 io o;
 float3 p=mul(unity_ObjectToWorld,vertex).xyz;
 float4 a=earth(p.xz);
 p.y=elev(a);
 float3 v=p-_WorldSpaceCameraPos;
 float3 col=meadow(a.b,p.y,p.xz)*incident(slope(p.xz,4),a.a,normalize(v))*cloudCover(p.xz);
 o.c=float4(mist(lit(col,.15),length(v),normalize(v)),p.y);
 o.pos=UnityWorldToClipPos(p);
 return o;
}
float4 frag(io i):SV_Target{clip(i.c.a);return float4(i.c.rgb,1);}
ENDCG
}
}
}
