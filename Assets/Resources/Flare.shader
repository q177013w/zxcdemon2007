Shader "Steppe/Flare" {
SubShader {
Tags {"Queue"="Transparent+1" "RenderType"="Transparent" "DisableBatching"="True"}
Pass {
Cull Off Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
#pragma multi_compile_instancing
#include "Altai.cginc"
struct app{float4 vertex:POSITION;float3 normal:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct io{float4 pos:SV_POSITION;float3 flame:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float3 center=unity_ObjectToWorld._m03_m13_m23;
 float2 uv=v.normal.xy;
 float3 right=normalize(cross(float3(0,1,0),_WorldSpaceCameraPos-center));
 float3 p=center+(v.vertex.xyz-.5)*float3(.37,0,.37);
 p+=right*uv.x*.44;
 p.y+=.093+(.34+.21*v.vertex.y)*(uv.y+1);
 o.pos=UnityWorldToClipPos(p);o.flame=float3(uv.x,uv.y*.5+.5,v.vertex.z*32);return o;
}
float4 frag(io i):SV_Target{
 float2 q=i.flame.xy;float t=_Time.y*3.65+i.flame.z;
 q.x+=q.y*(.21*sin(q.y*8.-t*1.63)-.15);
 float2 p=float2(q.x*4.+i.flame.z,q.y*3.-t);
 float noise=.58*valueNoise(p)+.31*valueNoise(p*2.33)+.11*valueNoise(p*5);
 float h=.94-length(q*float2(1.13,1.14))+.96*(noise-.52);
 float a=smoothstep(.02,.31,h)*smoothstep(0,.11,q.y);
 float3 c=lerp(float3(1,.147,.011),float3(1,.71,.071),smoothstep(.13,.41,h));
 c=lerp(c,float3(1,.97,.65),smoothstep(.32,.68,h));
 return float4(c,a);
}
ENDCG
}
}
}
