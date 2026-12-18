Shader "Steppe/Horizon" {
Properties { _MainTex("Sky",2D)="white"{} }
SubShader {
Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
Cull Off ZWrite Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
sampler2D _MainTex;
struct a2v { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
v2f vert(a2v i) {
 v2f o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(i.vertex); o.dir=i.vertex.xyz; return o;
}
float4 frag(v2f i) : SV_Target {
 float3 d=normalize(i.dir);
 float u=atan2(d.x,d.z)/3.141593+.584;
 float v=.21+asin(d.y)*.95;
 float3 c=tex2D(_MainTex,clamp(float2(1-abs(frac(u*.5)*2-1),v),.002,.998)).rgb;
 return float4(lerp(c,float3(.12,.22,.35),smoothstep(.77,1.22,v)),1);
}
ENDCG
}
}
}
