Shader "Steppe/Flight" {
SubShader {
Tags {"RenderType"="Opaque" "DisableBatching"="True"}
Pass {
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
#pragma multi_compile_instancing
#include "Altai.cginc"
struct app{ float4 vertex:POSITION; float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct io{float4 pos:SV_POSITION;float3 c:COLOR; UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float k=v.normal.x;
 float wingSpan=length(mul((float3x3)unity_ObjectToWorld,float3(1,0,0)));
 float small=1-smoothstep(.3,.9,wingSpan);
 float t=_Time.y*(9.2+small*14+v.normal.z*.057)+v.normal.y;
 v.vertex.z+=small*3*sin(.68*_Time.y+v.normal.y);
 v.vertex.x+=small*7*cos(.73*_Time.y+v.normal.y);
 v.vertex.y+=small*4*sin(.84*_Time.y+v.normal.y);
 float wing=sin(t-k*.67)*(.37+.26*sin(t*.097));
 v.vertex.y+=k*wing+.17*sin(t*.4);
 v.vertex.x*=1-k*wing*wing*.34;
 float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
 float3 view=p-_WorldSpaceCameraPos;
 o.c=mist(float3(.092,.082,.095),length(view),normalize(view));
 o.pos=UnityWorldToClipPos(p);
 return o;
}
float4 frag(io i):SV_Target{return float4(i.c,1);}
ENDCG
}
}
}
